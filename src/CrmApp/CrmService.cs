using CrmApp.Repositories;

namespace CrmApp;

public interface ICrmService
{
    List<Customer> GetAll();
    Customer? GetById(int id);
    void Add(Customer customer);
    void Update(Customer customer);
    void Delete(int id);
    void Archive(int id);
    List<Customer> Search(string query);
    List<Note> GetNotes();
    void AddNote(Note note);
    void DeleteNote(int id);
    double GetTotalValue();
    void SendWelcomeMail(Customer customer);
    string Stats();
    string ExportCsv();
}

public class CrmService(ICustomerRepository customerRepository, INoteRepository noteRepository) : ICrmService
{
    private readonly ICustomerRepository _customerRepository = customerRepository;
    private readonly INoteRepository _noteRepository = noteRepository;

    public List<Customer> GetAll() => _customerRepository.GetAll().ToList();

    public Customer? GetById(int id) => _customerRepository.GetById(id);

    public void Add(Customer customer)
    {
        var customers = _customerRepository.GetAll();

        if (customers.Any(existingCustomer => existingCustomer.Email == customer.Email))
        {
            throw new InvalidOperationException("E-post finns redan");
        }

        customer.Id = customers.Count + 1;

        _customerRepository.Add(customer);
    }

    public void Update(Customer customer)
    {
        var oldCustomer = _customerRepository.GetById(customer.Id);

        if (oldCustomer == null)
        {
            return;
        }

        if (customer.Email.Contains("@") == false)
        {
            throw new InvalidOperationException("Ogiltig e-post");
        }

        if (customer.Name == "")
        {
            throw new InvalidOperationException("Namn saknas");
        }

        oldCustomer.Name = customer.Name;
        oldCustomer.Email = customer.Email;
        oldCustomer.Company = customer.Company;
        oldCustomer.DealValue = customer.DealValue;

        _customerRepository.Update(oldCustomer);
    }

    public void Delete(int id) => _customerRepository.Delete(id);

    public void Archive(int id)
    {
        Customer? customer = _customerRepository.GetById(id);

        if (customer is null)
        {
            return;
        }

        customer.Archive();

        _customerRepository.Update(customer);
    }

    public List<Customer> Search(string query) => _customerRepository
        .GetAll()
        .Where(customer => customer.Name.Contains(query) || customer.Company.ToLower().Contains(query.ToLower()))
        .ToList();


    public List<Note> GetNotes() => _noteRepository.GetAll().ToList();

    public void AddNote(Note note)
    {
        note.Id = _noteRepository.GetAll().Count + 1;

        _noteRepository.Add(note);
    }

    public void DeleteNote(int id) => _noteRepository.Delete(id);

    public double GetTotalValue() => _customerRepository.GetAll().Sum(c => c.DealValue);

    public void SendWelcomeMail(Customer customer)
    {
        Console.WriteLine("Skickar mejl till " + customer.Email + ": Välkommen " + customer.Name);
    }

    public string Stats()
    {
        int activeCustomerCount = 0, leadCustomerCount = 0, lostCustomerCount = 0;
        double activeDealValueSum = 0, leadDealValueSum = 0, lostDealValueSum = 0;

        var customers = _customerRepository.GetAll();

        foreach (var customer in customers)
        {
            if (customer.Status == "Active")
            {
                activeCustomerCount++;
                activeDealValueSum += customer.DealValue;
            }
            else if (customer.Status == "Lead")
            {
                leadCustomerCount++;
                leadDealValueSum += customer.DealValue;
            }
            else if (customer.Status == "Lost")
            {
                lostCustomerCount++;
                lostDealValueSum += customer.DealValue;
            }
        }

        string statsSummary = "";

        if (activeCustomerCount > 0)
        {
            statsSummary += "Active: " + activeCustomerCount + " st, snitt " + activeDealValueSum / activeCustomerCount + "\n";
        }

        if (leadCustomerCount > 0)
        {
            statsSummary += "Lead: " + leadCustomerCount + " st, snitt " + leadDealValueSum / leadCustomerCount + "\n";
        }

        if (lostCustomerCount > 0)
        {
            statsSummary += "Lost: " + lostCustomerCount + " st, snitt " + lostDealValueSum / lostCustomerCount + "\n";
        }

        Console.WriteLine(statsSummary);

        return statsSummary;
    }

    public string ExportCsv()
    {
        var customers = _customerRepository.GetAll();

        var csv = "id;namn;epost\n";
        foreach (var customer in customers)
            csv += customer.Id + ";" + customer.Name + ";" + customer.Email + "\n";

        return csv;
    }
}
