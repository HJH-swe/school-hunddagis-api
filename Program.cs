var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Skapa hundar och spara i en lista
// id, name, breed, present
// måste göras innan endpoints
var dogs = new List<Dog>
{
    new Dog { Id = 1, Name = "Jeezly", Breed = "Vizsla", Present = true },
    new Dog { Id = 2, Name = "Steven", Breed = "Mongrel", Present = true },
    new Dog { Id = 3, Name = "Jeff", Breed = "German Pointer", Present = false },
    new Dog { Id = 4, Name = "Bob", Breed = "Labrador", Present = true }
};

app.MapGet("/", () => "Welcome to Doggy Daycare!");
app.MapGet("/dogs", () => GetAllDogs(dogs));
app.MapGet("/dogs/{id}", (int id) => GetDog(dogs, id));     // måste ha id-parametern innan =>
app.MapPost("/dogs/new", (int id, string name, string breed, bool present) => NewDog(dogs, id, name, breed, present));
app.MapDelete("/dogs/remove/{id}", (int id) => RemoveDog(dogs, id));
app.MapPatch("/dogs/checkin/{id}", (int id) => CheckInDog(dogs, id));
app.MapPatch("/dogs/checkout/{id}", (int id) => CheckOutDog(dogs, id));

app.Run();



string GetAllDogs(List<Dog> dogs)
{
    string allDogs = "";
    foreach (var dog in dogs)
    {
        allDogs += $"Id: {dog.Id}, Name: {dog.Name}, Breed: {dog.Breed}, Present: {dog.Present}\n";
    }
    return allDogs;
}

string GetDog(List<Dog> dogs, int id)
{
    foreach (var dog in dogs)
    {
        if (dog.Id == id)
        {
            return $"Id: {dog.Id}, Name: {dog.Name}, Breed: {dog.Breed}, Present: {dog.Present}\n";
        }
    }
    return $"Dog with Id {id} not found\n";
}

string NewDog (List<Dog> dogs, int id, string name, string breed, bool present)
{
    dogs.Add(new Dog { Id = id, Name = name, Breed = breed, Present = present });
    return $"Dog added:\nId: {id}, Name: {name}, Breed: {breed}, Present: {present}\n";
}

string RemoveDog(List<Dog> dogs, int id)
{
    foreach (var dog in dogs)
    {
        if (dog.Id == id)
        {
            dogs.Remove(dog);
            return $"Dog removed:\nId: {dog.Id}, Name: {dog.Name}, Breed: {dog.Breed}\n";
        }
    }
    return $"Dog with Id {id} not found";
}

string CheckInDog(List<Dog> dogs, int id)
{
    foreach (var dog in dogs)
    {
        if (dog.Id == id)
        {
            dog.Present = true;
            return $"Dog checked in:\nId: {dog.Id}, Name: {dog.Name}, Breed: {dog.Breed}, Present: {dog.Present}\n";
        }
    }
    return $"Dog with Id {id} not found";
}

string CheckOutDog(List<Dog> dogs, int id)
{
    foreach (var dog in dogs)
    {
        if (dog.Id == id)
        {
            dog.Present = false;
            return $"Dog checked out:\nId: {dog.Id}, Name: {dog.Name}, Breed: {dog.Breed}, Present: {dog.Present}\n";
        }
    }
    return $"Dog with Id {id} not found";
}