using System.Reflection;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using IniciASP.Services;
using InstitutApp;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Serveis: tot es registra ABANS de builder.Build()
builder.Services.AddDbContext<InstitutContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Institut")).UseLazyLoadingProxies());

builder.Services.AddControllers().AddJsonOptions(o =>
{
    var j = o.JsonSerializerOptions;
    j.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    j.Converters.Add(new JsonStringEnumConverter());
    j.PropertyNamingPolicy = null;
    j.NumberHandling = JsonNumberHandling.Strict;   // els int són integer, no "integer | string"
    j.TypeInfoResolver = new DefaultJsonTypeInfoResolver
    {
        Modifiers =
        {
            t =>
            {
                foreach (var p in t.Properties.ToList())
                {
                    if (p.AttributeProvider is MemberInfo m &&
                        Attribute.IsDefined(m, typeof(JsonIgnoreAttribute), true))
                        t.Properties.Remove(p);
                }
            }
        }
    };
});

// El document OpenAPI es genera amb aquestes opcions: sense Strict, Swagger UI no deixa enviar els int
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);

builder.Services.AddScoped<ProfessorService>();   // un per servei

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Crea la BD si no existeix (no l'actualitza: si canvies el model, esborra Institut.db)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<InstitutContext>();
    context.Database.EnsureCreated();

    // Seed: només s'insereix si la BD és buida
    if (!context.Professor.Any())
    {
        var claudia = new Professor { Nom = "Claudia", Cognom = "Reina", HoresAssignades = 18 };
        var isma = new Professor { Nom = "Ismael", Cognom = "Pajuelo", HoresAssignades = 20 };
        var marc = new Professor { Nom = "Marc", Cognom = "Artó", HoresAssignades = 16 };

        var bd = new Modul { Codi = "M0484", Nom = "Bases de dades", Hores = 198 };
        var ad = new Modul { Codi = "M0486", Nom = "Accés a dades", Hores = 132 };
        var psp = new Modul { Codi = "M0490", Nom = "Programació de serveis i processos", Hores = 99 };

        // Professor N:M Modul (taula Imparteix)
        claudia.Moduls.Add(bd);
        claudia.Moduls.Add(ad);
        isma.Moduls.Add(ad);
        isma.Moduls.Add(psp);
        marc.Moduls.Add(bd);

        // Grup 1:1 Professor (tutor) i Grup N:M Modul (taula Cursa)
        var primer = new Grup { Nom = "1r DAMVi", Tutor = claudia };
        primer.Moduls.Add(bd);
        var segon = new Grup { Nom = "2n DAMVi", Tutor = marc };
        segon.Moduls.Add(ad);
        segon.Moduls.Add(psp);

        // Amb els professors i els grups, EF insereix també els mòduls i les relacions
        context.Professor.AddRange(claudia, isma, marc);
        context.Grup.AddRange(primer, segon);
        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();                       // genera /openapi/v1.json
    app.UseSwaggerUI(o =>                   // pàgina /swagger que llegeix aquest JSON
        o.SwaggerEndpoint("/openapi/v1.json", "IniciASP v1"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
