using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using THOK.api.Models;

namespace THOK.admin.Commands
{
    internal class DeleteCommand : ICommand
    {
        private readonly Product _product;
        private readonly List<Product> _products;

        public DeleteCommand(Product product, List<Product> products)
        {
            _product = product;
            _products = products;
        }
        public void Execute()
        {
            _products.Remove(_product);
        }

        public void Undo()
        {
            _products.Add(_product);
        }
    }
}
