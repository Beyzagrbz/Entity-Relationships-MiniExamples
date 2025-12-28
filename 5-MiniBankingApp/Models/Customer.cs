using _5_MiniBankingApp.Enums;
using _5_MiniBankingApp.Models;

namespace _5_MiniBankingApp.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<Account> Accounts { get; set; }//1-N
    }
}
public class Account
{
    public int Id { get; set; }
    


    public int CustomerId { get; set; }//Tek Customer
    public Customer Customer { get; set; }

    public ICollection<Transaction> Transactions { get; set; }//1-N ilişkisi

    //Account Kendi Id'si üzerinden karta Erişecek.
    public Cart Cart { get; set; }//Navigation
}
public class CheckingAccount:Account //Vadesiz
{
  

}
public class CreditAccount : Account //Vadeli
{
    public int CreditLimit { get; set; }

}

public  class Transaction
{
    public int Id { get; set; }
    public TransactionType TransactionType { get; set; }
    public DateTime TransactionDateTime { get; set; }
    public decimal TransactionAmount { get; set; }


    public int AccountId { get; set; }//Tek Account için tutulur.
    public Account Account { get; set; }

  
}

//HER HESABIN BİR KARTI,HER KARTIN BİR HESABI OLMAK DURUMUNDA.

//Cart Account olmadan var olamaz
public class Cart
{
    public  int Id { get; set; }//1-1 ilişkide aynıIdDen çağrılabilir.PK+FK
    public string Name{ get; set; }
    public string Cvv { get; set; }
    public  DateTime ExpireDate { get; set; }



  //  public int AccountId { get; set; }//FK bu fazla oldu.
    public Account Account { get; set; }//Navigation
}