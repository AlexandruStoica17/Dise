using System;
using System.ComponentModel.DataAnnotations;

namespace API.Entities;

public class Group
{
      [Key]
    public required string Name { get; set; }
    public List<Connection> Connections { get; set; } = [];
}