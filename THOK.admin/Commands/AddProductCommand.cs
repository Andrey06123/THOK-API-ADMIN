using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using THOK.api.Models;

namespace THOK.admin.Commands
{
    internal class AddProductCommand : ICommand
    {
        private readonly Product _product;
        private readonly List<Product> _products;

        public AddProductCommand(Product product, List<Product> products)
        {
            _product = product;
            _products = products;
        }

        public void Execute()
        {
            _products.Add(_product);
        }

        public void Undo()
        {
            _products.Remove(_product);
        }
    }
}
