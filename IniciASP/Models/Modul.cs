using System.Text.Json.Serialization;

namespace InstitutApp;

public class Modul
{
    public int ModulID { get; set; }
    public string Codi { get; set; }
    public string Nom { get; set; }
    public int Hores { get; set; }

    // N:M amb Professor (taula Imparteix)
    [JsonIgnore]
    public virtual ICollection<Professor> Professors { get; set; }

    // N:M amb Grup (taula Cursa)
    [JsonIgnore]
    public virtual ICollection<Grup> Grups { get; set; }

    public Modul()
    {
        Professors = new List<Professor>();
        Grups = new List<Grup>();
    }

    public override string ToString()
    {
        return $"Modul {{ModulID = {ModulID}, Codi = {Codi}, Nom = {Nom}, Hores = {Hores}}}";
    }
}
