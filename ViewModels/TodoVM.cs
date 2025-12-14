using System.ComponentModel.DataAnnotations;

public class TodoVM
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le libellé est obligatoire")]
    [StringLength(100, ErrorMessage = "Le libellé ne doit pas dépasser 100 caractères")]
    public required string Libelle { get; set; }

    [Required(ErrorMessage = "La description est obligatoire")]
    public required string Description { get; set; }

    [Required]
    public required string State { get; set; }

    [DataType(DataType.Date)]
    public DateTime? DateLimite { get; set; }
}
