using VegetableStore.Models;
using System.Collections.Generic;


namespace VegetableStore.Validation;
//1
public class VegetableValidator
{

    public static List<string> Validate(string name, string type, decimal price)
    {
        var errors = new List<string>();

        if (string.IsNullOrEmpty(name))
        {

        errors.Add("Назва не може бути порожньою.");
        
        }

        if (string.IsNullOrEmpty(type))
        {

        errors.Add("Type cannot be empty");
        
        }

        if (price <= 0)
        {

        errors.Add("Price cannot be 0 or negative");

        }

        if (name.Trim().Length > 50)
        {

        errors.Add("Name cannot be more than 50 characters");
        
        }

        return errors;

    }
    
}