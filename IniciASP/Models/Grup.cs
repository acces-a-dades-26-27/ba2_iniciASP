using System.Text.Json.Serialization;

namespace InstitutApp;

public class Grup
{
    public int GrupID { get; set; }
    public string Nom { get; set; }

    // 1:1 amb Professor (tutor). La FK TutorID és a la taula Grup
    [JsonIgnore]
    public virtual Professor? Tutor { get; set; }

    // N:M amb Modul (taula Cursa)
    [JsonIgnore]
    public virtual ICollection<Modul> Moduls { get; set; }

    public Grup()
    {
        Moduls = new List<Modul>();
    }

    public override string ToString()
    {
        return $"Grup {{GrupID = {GrupID}, Nom = {Nom}}}";
    }
}
