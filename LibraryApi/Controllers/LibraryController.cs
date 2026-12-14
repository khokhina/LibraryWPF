using System;
using System.Linq;
using System.Web.Http;
using Library;

namespace LibraryApi.Controllers
{
    [RoutePrefix("api/library")]
    public class LibraryController : ApiController
    {
        public class IssueBookRequest
        {
            public int ReaderId { get; set; }
            public int BookId { get; set; }
            public int UserId { get; set; }
            public DateTime? DueDate { get; set; }
        }

        // 1. Получение списка книг и поиск (READ)
        // GET: api/library/books
        [HttpGet]
        [Route("books")]
        public IHttpActionResult GetBooks(string title = null, string author = null, string isbn = null)
        {
            using (var db = new user63_dbEntities())
            {
                var query = db.KP_Books.AsQueryable();

                if (!string.IsNullOrWhiteSpace(title))
                    query = query.Where(b => b.title.Contains(title));

                if (!string.IsNullOrWhiteSpace(author))
                    query = query.Where(b => b.author.Contains(author));

                if (!string.IsNullOrWhiteSpace(isbn))
                    query = query.Where(b => b.isbn.Contains(isbn));

                var books = query.Select(b => new
                {
                    b.id,
                    b.isbn,
                    b.title,
                    b.author,
                    b.publisher,
                    b.publishYear,
                    b.pageCount,
                    b.price,
                    b.totalCopies,
                    b.availableCopies,
                    KnowledgeAreaCode = b.KP_KnowledgeAreas.code,
                    KnowledgeArea = b.KP_KnowledgeAreas.name
                }).ToList();

                return Ok(books);
            }
        }

        // 2. Получение списка читателей и поиск (READ)
        // GET: api/library/readers
        [HttpGet]
        [Route("readers")]
        public IHttpActionResult GetReaders(string search = null)
        {
            using (var db = new user63_dbEntities())
            {
                var query = db.KP_Readers.AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                    query = query.Where(r => r.last_name.Contains(search) || r.ticketNumber.Contains(search));

                var readers = query.Select(r => new
                {
                    r.id,
                    r.ticketNumber,
                    r.last_name,
                    r.name,
                    r.faculty,
                    r.groupName,
                    r.phone
                }).ToList();

                return Ok(readers);
            }
        }

        // 3. Оформление выдачи книги читателю (CREATE)
        // POST: api/library/loans/issue
        [HttpPost]
        [Route("loans/issue")]
        public IHttpActionResult IssueBook([FromBody] IssueBookRequest request)
        {
            if (request == null || request.ReaderId <= 0 || request.BookId <= 0)
                return BadRequest("Некорректные данные запроса.");

            using (var db = new user63_dbEntities())
            {
                var reader = db.KP_Readers.Find(request.ReaderId);
                if (reader == null) return NotFound();

                var book = db.KP_Books.Find(request.BookId);
                if (book == null) return NotFound();

                if (book.availableCopies <= 0)
                    return BadRequest("Нет доступных экземпляров данной книги.");

                var loan = new KP_BookLoans
                {
                    id_reader = request.ReaderId,
                    id_book = request.BookId,
                    id_user = request.UserId > 0 ? request.UserId : 1,
                    loanDate = DateTime.Today,
                    dueDate = request.DueDate ?? DateTime.Today.AddDays(14),
                    returnDate = null
                };

                db.KP_BookLoans.Add(loan);
                book.availableCopies -= 1;
                db.SaveChanges();

                return Ok(new
                {
                    Message = "Выдача книги успешно оформлена.",
                    LoanId = loan.id,
                    DueDate = loan.dueDate.ToString("yyyy-MM-dd")
                });
            }
        }

        // 4. Оформление возврата книги (UPDATE)
        // PUT: api/library/loans/return/{loanId}
        [HttpPut]
        [Route("loans/return/{loanId:int}")]
        public IHttpActionResult ReturnBook(int loanId)
        {
            using (var db = new user63_dbEntities())
            {
                var loan = db.KP_BookLoans.Find(loanId);
                if (loan == null) return NotFound();

                if (loan.returnDate != null)
                    return BadRequest("Данная книга уже была возвращена ранее.");

                loan.returnDate = DateTime.Today;

                var book = db.KP_Books.Find(loan.id_book);
                if (book != null)
                    book.availableCopies += 1;

                db.SaveChanges();

                return Ok(new
                {
                    Message = "Возврат книги успешно зарегистрирован.",
                    LoanId = loan.id,
                    ReturnDate = loan.returnDate.Value.ToString("yyyy-MM-dd")
                });
            }
        }

        // 5. Получение списка читателей-должников (READ)
        // GET: api/library/debtors
        [HttpGet]
        [Route("debtors")]
        public IHttpActionResult GetDebtors()
        {
            using (var db = new user63_dbEntities())
            {
                DateTime today = DateTime.Today;

                var debtors = db.KP_BookLoans
                    .Where(l => l.returnDate == null && l.dueDate < today)
                    .ToList()
                    .Select(l => new
                    {
                        LoanId = l.id,
                        TicketNumber = l.KP_Readers.ticketNumber,
                        ReaderName = $"{l.KP_Readers.last_name} {l.KP_Readers.name}",
                        Faculty = l.KP_Readers.faculty,
                        Group = l.KP_Readers.groupName,
                        Phone = l.KP_Readers.phone,
                        BookTitle = l.KP_Books.title,
                        ISBN = l.KP_Books.isbn,
                        LoanDate = l.loanDate.ToString("yyyy-MM-dd"),
                        DueDate = l.dueDate.ToString("yyyy-MM-dd"),
                        OverdueDays = (today - l.dueDate).Days
                    })
                    .OrderByDescending(d => d.OverdueDays)
                    .ToList();

                return Ok(debtors);
            }
        }

        // 6. Удаление книги по идентификатору (DELETE)
        // DELETE: api/library/books/{id}
        [HttpDelete]
        [Route("books/{id:int}")]
        public IHttpActionResult DeleteBook(int id)
        {
            using (var db = new user63_dbEntities())
            {
                var book = db.KP_Books.Find(id);
                if (book == null)
                    return NotFound();

                if (db.KP_BookLoans.Any(l => l.id_book == id))
                    return BadRequest("Невозможно удалить книгу, так как она числится в журнале выдачи.");

                db.KP_Books.Remove(book);
                db.SaveChanges();

                return Ok(new { Message = "Книга успешно удалена из каталога.", BookId = id });
            }
        }
    }
}
