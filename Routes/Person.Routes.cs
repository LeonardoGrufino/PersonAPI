using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Person.Data;
using Person.Models;

namespace Person.Routes
{

    public static class PersonRoute
    {
        public static void PersonRoutes(this WebApplication app)
        {
            var route = app.MapGroup("/person");

            route.MapPost("", async (PersonRequest req, PersonContext context) =>
            {
                var person = new PersonModel(req.Name, req.password, req.cpf);
                await context.AddAsync(person);
                await context.SaveChangesAsync();
            } );


            route.MapGet("", async (PersonContext context) =>
            {
               var persons = await context.Persons.ToListAsync();
                return Results.Ok(persons);
            } );

            route.MapPut("{id:guid}", async (Guid id, PersonRequest req, PersonContext context) => 
            { 
                var person = await context.Persons.FirstOrDefaultAsync(x => x.Id == id);

                if (person == null)
                    return Results.NotFound();

                person.Changename(req.Name);
                await context.SaveChangesAsync();

                person.Changepassword(req.password);
                await context.SaveChangesAsync();

                person.ChangeCPF(req.cpf);
                await context.SaveChangesAsync();

                return Results.Ok(person);
            });

            route.MapDelete("{id:guid}", async (Guid id, PersonContext context) =>
            {
                var person = await context.Persons.FirstOrDefaultAsync(x => x.Id == id);

                if (person == null)
                    return Results.NotFound();

                person.SetInactive();
                await context.SaveChangesAsync();

                return Results.Ok(person);
            });

        }
    }
}
