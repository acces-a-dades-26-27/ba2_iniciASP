using System.Text.Json.Serialization;

namespace InstitutApp;

public class Professor
{
    public int ProfessorID { get; set; }
    public string Nom { get; set; }
    public string Cognom { get; set; }
    public int HoresAssignades { get; set; }

    // N:M amb Modul (taula Imparteix)
    [JsonIgnore]
    public virtual ICollection<Modul> Moduls { get; set; }

    // 1:1 amb Grup: el grup del qual és tutor (pot no ser-ho de cap)
    [JsonIgnore]
    public virtual Grup? GrupTutoritzat { get; set; }

    public Professor()
    {
        Moduls = new List<Modul>();
    }

    public override string ToString()
    {
        return $"Professor {{ProfessorID = {ProfessorID}, Nom = {Nom}, Cognom = {Cognom}, HoresAssignades = {HoresAssignades}}}";
    }
}