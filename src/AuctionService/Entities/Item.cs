using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace AuctionService.Entities;

[Table("Items")]
public class Item
{
    public Guid Id { get; set; }
    public string Make { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public string Color { get; set; }
    public int Mileage { get; set; }
    public string ImageUrl { get; set; }

    // * nav propreties
    public Auction Auction { get; set; }
    public Guid AuctionId { get; set; }
}


/* navigation properties
    - used to define relationships between entities in an ORM (Object-Relational Mapping) framework like Entity Framework.
    - allow you to navigate from one entity to related entities.
    - typically represented as properties in your entity classes that reference other entities or collections of entities.
    - help in loading related data, managing relationships, and performing queries that involve multiple related entities.
*/