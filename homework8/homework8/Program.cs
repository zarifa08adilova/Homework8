using System.Text.Json;

internal class Program
{
    class Country
    {
        public string name { get; set; }
        public string code { get; set; }
        public string capital { get; set; }
        public string region { get; set; }
        public long population { get; set; }
        public string currency { get; set; }

        public override string ToString() => $@"name:{name}
code:{code}
capital:{capital}
region:{region}
population:{population}
currency:{currency}
";

        public static List<Country> LoadCountries()
        {
            string file = File.ReadAllText("countries.json");
            return JsonSerializer.Deserialize<List<Country>>(file);
        }

        public static void SaveCountries(List<Country> countries)
        {
            string json = JsonSerializer.Serialize(countries, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("countries.json", json);
        }

        public static Country AddCountry()
        {
            Console.Write("Name of the new country: ");
            string NewCountryName = Console.ReadLine();
            Console.Write("Code of the new country: ");
            string NewCountryCode = Console.ReadLine();
            Console.Write("Capital of the new country: ");
            string NewCountryCapital = Console.ReadLine();
            Console.Write("Region of the new country: ");
            string NewCountryRegion = Console.ReadLine();

            Console.Write("Population of the new country: ");
            long NewCountryPopulation;
            while (!long.TryParse(Console.ReadLine(), out NewCountryPopulation))
            {
                Console.Write("Invalid number, try again: ");
            }

            Console.Write("Currency of the new country: ");
            string NewCountryCurrency = Console.ReadLine();

            Country NewCountry = new Country()
            {
                name = NewCountryName,
                code = NewCountryCode,
                capital = NewCountryCapital,
                region = NewCountryRegion,
                population = NewCountryPopulation,
                currency = NewCountryCurrency,
            };

            return NewCountry;
        }

        public static void DeleteCountry(List<Country> countries)
        {
            Console.Write("Name of the country to delete: ");
            string CountryNameToDelete = Console.ReadLine();

            for (int i = 0; i < countries.Count; i++)
            {
                if (countries[i].name.ToLower() == CountryNameToDelete.ToLower())
                {
                    countries.RemoveAt(i);
                    Console.WriteLine("Country deleted: " + CountryNameToDelete);
                    return;
                }
            }

            Console.WriteLine("Country name not found.");
        }

        public static void UpdateCountry(List<Country> countries)
        {
            Console.Write("Name of the country to update: ");
            string CountryNameToUpdate = Console.ReadLine();

            for (int i = 0; i < countries.Count; i++)
            {
                if (countries[i].name.ToLower() == CountryNameToUpdate.ToLower())
                {
                    Console.WriteLine("Enter the new data:");
                    countries[i] = AddCountry();
                    Console.WriteLine("Country updated: " + CountryNameToUpdate);
                    return;
                }
            }

            Console.WriteLine("Country name not found.");
        }

        public static void SearchCountry(List<Country> countries)
        {
            Console.Write("Name of the country: ");
            string CountryName = Console.ReadLine();

            foreach (var c in countries)
            {
                if (CountryName.ToLower() == c.name.ToLower())
                {
                    Console.WriteLine("Country found.\n" + c);
                    return;
                }
            }

            Console.WriteLine("Country was not found.");
        }

        public static void ShowAllCountries(List<Country> countries)
        {
            foreach (var country in countries)
            {
                Console.WriteLine(country);
            }
        }

        public static void Menu(List<Country> countries)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("1. Add a new country");
                Console.WriteLine("2. Delete a country by name");
                Console.WriteLine("3. Update a country");
                Console.WriteLine("4. Search a country by name");
                Console.WriteLine("5. Show all countries");
                Console.WriteLine("0. Exit");

                Console.Write("Option: ");
                int option;
                if (!int.TryParse(Console.ReadLine(), out option))
                {
                    Console.WriteLine("Invalid option.");
                    continue;
                }

                switch (option)
                {
                    case 1:
                        countries.Add(AddCountry());
                        SaveCountries(countries);
                        break;
                    case 2:
                        DeleteCountry(countries);
                        SaveCountries(countries);
                        break;
                    case 3:
                        UpdateCountry(countries);
                        SaveCountries(countries);
                        break;
                    case 4:
                        SearchCountry(countries);
                        break;
                    case 5:
                        ShowAllCountries(countries);
                        break;
                    case 0:
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }
    }

    static void Main(string[] args)
    {
        List<Country> countries = Country.LoadCountries();
        Country.Menu(countries);
    }
}