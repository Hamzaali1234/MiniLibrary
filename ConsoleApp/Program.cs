
using Domain.Models;
using Domain.Interfaces;
using Infrastructure.Repositories;

IAuthorRepository authorRepository = new AuthorRepository();
IBookRepository bookRepository = new BookRepository();

while (true)
{
    Console.WriteLine("\n===== MINI LIBRARY =====");

    Console.WriteLine("1. Show all authors");
    Console.WriteLine("2. Get author by ID");
    Console.WriteLine("3. Add author");
    Console.WriteLine("4. Update author");
    Console.WriteLine("5. Delete author");

    Console.WriteLine("6. Show all books");
    Console.WriteLine("7. Get book by ID");
    Console.WriteLine("8. Add book");
    Console.WriteLine("9. Update book");
    Console.WriteLine("10. Delete book");

    Console.WriteLine("0. Exit");

    Console.Write("Choose: ");
    int choice = Convert.ToInt32(Console.ReadLine());

    if (choice == 1)
    {
        var authors = await authorRepository.GetAllAsync();

        foreach (var author in authors)
        {
            Console.WriteLine($"ID: {author.Id}");
            Console.WriteLine($"Name: {author.Name}");
            Console.WriteLine($"Country: {author.Country}");
            Console.WriteLine("----------------------");
        }
    }
    else if (choice == 2)
    {
        Console.Write("Enter author ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        var author = await authorRepository.GetByIdAsync(id);

        if (author != null)
        {
            Console.WriteLine($"ID: {author.Id}");
            Console.WriteLine($"Name: {author.Name}");
            Console.WriteLine($"Country: {author.Country}");
        }
        else
        {
            Console.WriteLine("Author not found!");
        }
    }
    else if (choice == 3)
    {
        Author author = new Author();

        Console.Write("Enter author name: ");
        author.Name = Console.ReadLine()!;

        Console.Write("Enter country: ");
        author.Country = Console.ReadLine();

        await authorRepository.AddAsync(author);

        Console.WriteLine("Author added successfully!");
    }
    else if (choice == 4)
    {
        Author author = new Author();

        Console.Write("Enter author ID: ");
        author.Id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter new name: ");
        author.Name = Console.ReadLine()!;

        Console.Write("Enter new country: ");
        author.Country = Console.ReadLine();

        await authorRepository.UpdateAsync(author);
        

        Console.WriteLine("Author updated successfully!");
    }
    else if (choice == 5)
    {
        Console.Write("Enter author ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        await authorRepository.DeleteAsync(id);

        Console.WriteLine("Author deleted successfully!");
    }
    else if (choice == 6)
    {
        var books = await bookRepository.GetAllAsync();

        foreach (var book in books)
        {
            Console.WriteLine($"ID: {book.Id}");
            Console.WriteLine($"Name: {book.Name}");
            Console.WriteLine($"Author ID: {book.AuthorId}");
            Console.WriteLine($"Publication Year: {book.PublicationYear}");
            Console.WriteLine("----------------------");
        }
    }
    else if (choice == 7)
    {
        Console.Write("Enter book ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        var book = await bookRepository.GetByIdAsync(id);

        if (book != null)
        {
            Console.WriteLine($"ID: {book.Id}");
            Console.WriteLine($"Name: {book.Name}");
            Console.WriteLine($"Author ID: {book.AuthorId}");
            Console.WriteLine($"Publication Year: {book.PublicationYear}");
        }
        else
        {
            Console.WriteLine("Book not found!");
        }
    }
    else if (choice == 8)
    {
        Book book = new Book();

        Console.Write("Enter book name: ");
        book.Name = Console.ReadLine()!;

        Console.Write("Enter author ID: ");
        book.AuthorId = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter publication year: ");
        book.PublicationYear = Convert.ToInt32(Console.ReadLine());

        await bookRepository.AddAsync(book);

        Console.WriteLine("Book added successfully!");
    }
    else if (choice == 9)
    {
        Book book = new Book();

        Console.Write("Enter book ID: ");
        book.Id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter new book name: ");
        book.Name = Console.ReadLine()!;

        Console.Write("Enter author ID: ");
        book.AuthorId = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter publication year: ");
        book.PublicationYear = Convert.ToInt32(Console.ReadLine());

        await bookRepository.UpdateAsync(book);

        Console.WriteLine("Book updated successfully!");
    }
    else if (choice == 10)
    {
        Console.Write("Enter book ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        await bookRepository.DeleteAsync(id);

        Console.WriteLine("Book deleted successfully!");
    }
    else if (choice == 0)
    {
        Console.WriteLine("Goodbye!");
        break;
    }
    else
    {
        Console.WriteLine("Wrong choice!");
    }
}
