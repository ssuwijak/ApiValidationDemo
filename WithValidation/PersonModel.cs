using System.ComponentModel.DataAnnotations;

namespace WithValidation;

public class PersonModel
{
    public int Id { get; set; }

    [Required]
    public required string FirstName { get; set; }

    [Required]
    [MinLength(2)]
    public required string LastName { get; set; }
}

