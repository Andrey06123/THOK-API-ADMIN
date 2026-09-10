using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using THOK.api.Models;

namespace THOK.admin.Commands;

public class EditProductCommand : ICommand
{
    private Product _OldProduct { get; }
    private Product _NewProduct { get; }
    private List<Product> _Products { get; }
    public EditProductCommand(Product oldProduct, Product newProduct, List<Product> products)
    {
        _OldProduct = oldProduct;
        _NewProduct = newProduct;
        _Products = products;
    }
    
    public void Execute()
    {
        _Products[_Products.IndexOf(_OldProduct)] = _NewProduct;
    }

    public void Undo()
    {
        _Products[_Products.IndexOf(_NewProduct)] = _OldProduct;
    }
}
