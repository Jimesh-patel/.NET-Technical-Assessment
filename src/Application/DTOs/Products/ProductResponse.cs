using System;
using System.Collections.Generic;
using Application.DTOs.Items;

namespace Application.DTOs.Products;

public class ProductResponse
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public ICollection<ItemResponse> Items { get; set; } = new List<ItemResponse>();
}
