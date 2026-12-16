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

public class CrmService : ICrmService
{
    public List<Customer> GetAll() => Store.Customers;

    public Customer? GetById(int id) => Store.Customers.FirstOrDefault(c => c.Id == id);

    public void Add(Customer customer)
    {
        if (Store.Customers.Any(existingCustomer => existingCustomer.Email == customer.Email))
        {
            throw new InvalidOperationException("E-post finns redan");
        }

        customer.Id = Store.Customers.Count + 1;

        Store.Customers.Add(customer);
    }

    public void Update(Customer customer)
    {
        var oldCustomer = GetById(customer.Id);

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
    }

    public void Delete(int id)
    {
        Store.Customers.RemoveAll(c => c.Id == id);
    }

    public void Archive(int id)
    {
        GetById(id)?.Archive();
    }

    public List<Customer> Search(string query)
    {
        List<Customer> matchingCustomers = Store.Customers
            .Where(customer => customer.Name.Contains(query) || customer.Company.ToLower().Contains(query.ToLower()))
            .ToList();

        return matchingCustomers;
    }

    public List<Note> GetNotes() => Store.Notes;

    public void AddNote(Note note)
    {
        note.Id = Store.Notes.Count + 1;
        Store.Notes.Add(note);
    }

    public void DeleteNote(int id)
    {
        Store.Notes.RemoveAll(n => n.Id == id);
    }

    public double GetTotalValue() => Store.Customers.Sum(c => c.DealValue);

    public void SendWelcomeMail(Customer customer)
    {
        Console.WriteLine("Skickar mejl till " + customer.Email + ": Välkommen " + customer.Name);
    }

    public string Stats()
    {
        int activeCustomerCount = 0, leadCustomerCount = 0, lostCustomerCount = 0;
        double activeDealValueSum = 0, leadDealValueSum = 0, lostDealValueSum = 0;

        foreach (var customer in Store.Customers)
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
        var csv = "id;namn;epost\n";
        foreach (var customer in Store.Customers)
            csv += customer.Id + ";" + customer.Name + ";" + customer.Email + "\n";
        return csv;
    }
}
