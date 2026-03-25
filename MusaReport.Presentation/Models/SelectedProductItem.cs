using CommunityToolkit.Mvvm.ComponentModel;
using MusaReport.Domain.Entities;
using System;

namespace MusaReport.Presentation.Models;

public partial class SelectedProductItem : ObservableObject
{
    public ProductCatalog Product { get; }

    public Guid ProductId => Product.Id;

    public string Name => Product.Name;

    public decimal Price => Product.Price;

    [ObservableProperty]
    private int quantity;

    public decimal Total => Price * Quantity;

    public SelectedProductItem(ProductCatalog product)
    {
        Product = product;
        Quantity = 1;
    }

    partial void OnQuantityChanged(int value)
    {
        OnPropertyChanged(nameof(Total));
    }

}
