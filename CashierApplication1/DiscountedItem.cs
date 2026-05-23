using System;

namespace CashierApplication1
{
    internal class DiscountedItem
    {
        private string name;
        private double price;
        private int quantity;
        private double discount;

        public DiscountedItem(string name, double price, int quantity, double discount)
        {
            this.name = name;
            this.price = price;
            this.quantity = quantity;
            this.discount = discount;
        }

        internal object getChange()
        {
            throw new NotImplementedException();
        }

        internal object getTotalPrice()
        {
            throw new NotImplementedException();
        }

        internal void setPayment(double paymentReceived)
        {
            throw new NotImplementedException();
        }
    }
}