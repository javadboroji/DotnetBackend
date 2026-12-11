using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DotnetBackend.Application.Inventory.Dto;

    public class InventoryIncreaseRequest
    {
    [Range(1, int.MaxValue)]

    public int Quantity { get; set; }
}

