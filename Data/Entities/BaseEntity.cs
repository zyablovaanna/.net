namespace Data.Entities;
using System.ComponentModel.DataAnnotations;

public class BaseEntity 
{
    public Guid Id { get; set; } = Guid.NewGuid();
}