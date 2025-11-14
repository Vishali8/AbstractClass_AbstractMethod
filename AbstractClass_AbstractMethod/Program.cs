using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AbstractClass_AbstractMethod
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SBI");
            IBank sbi = BankFactory.getBankObject("SBI");
            sbi.BankTransfer();
            sbi.CheckBalanace();
            sbi.MiniStatement();
            sbi.WithdrawMoney();
            Console.WriteLine("AXIX");
            IBank axix = BankFactory.getBankObject("AXIX");
            axix.BankTransfer();
            axix.CheckBalanace();
            axix.MiniStatement();
            axix.WithdrawMoney();
            Console.ReadKey();
        }
    }
    public abstract class IBank
    {
        public abstract void ValidateCard();
        public abstract void WithdrawMoney();
        public abstract void CheckBalanace();
        public abstract void BankTransfer();
        public abstract void MiniStatement();
    }

    public class BankFactory
    {
        public static IBank getBankObject(String TypeName)
        {
            IBank BankObject = null;
            if (TypeName == "SBI")
            {
                BankObject = new SBI();
            }
            else if(TypeName == "AXIX")
            {
                BankObject = new AXIX();
            }
            return BankObject;
    }
        public class SBI : IBank
        {
            public override void BankTransfer()
            {
                Console.WriteLine("SBI Bank Bank Transfer");
            }
            public override void CheckBalanace()
            {
                Console.WriteLine("SBI Bank Check Balanace");
            }
            public override void MiniStatement()
            {
                Console.WriteLine("SBI Bank Mini Statement");
            }
            public override void ValidateCard()
            {
                Console.WriteLine("SBI Bank Validate Card");
            }
            public override void WithdrawMoney()
            {
                Console.WriteLine("SBI Bank Withdraw Money");
            }
        }

        public class AXIX : IBank
        {
            public override void BankTransfer()
            {
                Console.WriteLine("AXIX Bank Bank Transfer");
            }
            public override void CheckBalanace()
            {
                Console.WriteLine("AXIX Bank Check Balanace");
            }
            public override void MiniStatement()
            {
                Console.WriteLine("AXIX Bank Mini Statement");
            }
            public override void ValidateCard()
            {
                Console.WriteLine("AXIX Bank Validate Card");
            }
            public override void WithdrawMoney()
            {
                Console.WriteLine("AXIX Bank Withdraw Money");
            }
        }
    }
}
