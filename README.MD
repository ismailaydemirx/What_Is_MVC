# 📌 What is MVC?

**MVC (Model-View-Controller)** is a software architectural pattern that separates an application into three main components. This separation helps manage complexity by decoupling the data (Model), the user interface (View), and the control logic (Controller). It is the industry standard for building scalable web applications with ASP.NET Core.

# 🔄 Request Flow Diagram

Understanding how a request moves through the system is key to mastering MVC:

```mermaid
sequenceDiagram
    participant User as 👤 User (Browser)
    participant Controller as ⚙️ Controller
    participant Model as 📊 Model
    participant View as 🖼️ View

    User->>Controller: HTTP Request (e.g., /Product)
    Controller->>Model: Fetch/Prepare Data
    Model-->>Controller: Return Data (List, Object, etc.)
    Controller->>View: Pass Data to View (return View(model))
    View-->>User: Return Rendered HTML Page
```
---

# 🚀 Building an MVC Web App with .NET 10

Creating a structured web application requires understanding how data flows between these three essential layers:

## 1️⃣ **Define the Model (Data Layer)**

The **Model** represents the data and the business logic of your application. It is a simple C# class that defines the properties of the object you are working with.

```csharp
namespace What_Is_MVC.Models;

public class Product 
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public string? Category { get; set; }
    public decimal Price { get; set; }
}
```

## 2️⃣ **Create the Controller (Logic Layer)**

The **Controller** acts as the brain. It processes incoming requests, prepares the data (Model), and passes it to the View. 

⚠️ **ATTENTION:** To return an HTML View, your class must inherit from `Controller`. If you inherit from `ControllerBase`, the `View()` method will not be available.

```csharp
using Microsoft.AspNetCore.Mvc;
using What_Is_MVC.Models;

public class ProductController : Controller
{
    public IActionResult Index()
    {
        // Mocking a data source
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 999.99 },
            new Product { Id = 2, Name = "Smartphone", Category = "Electronics", Price = 799.99 }
        };

        // The list is passed to the View here
        return View(products); 
    }
}
```

## 3️⃣ **Render the View (Presentation Layer)**

The **View** is the visual layer. It uses **Razor** syntax to display the data sent by the Controller. This is where the distinction between `@model` and `Model` is crucial.

```razor
@* 1. Define the DATA TYPE using lowercase @model *@
@model List<What_Is_MVC.Models.Product>

<h1>Product List</h1>
<ul>
    @* 2. Access the ACTUAL DATA using uppercase Model *@
    @foreach (var product in Model)
    {
        <li>
            <strong>@product.Name</strong> - @product.Category - @product.Price.ToString("C")
        </li>
    }
</ul>
```

---

# 💡 Key Technical Insights

### **The `@model` vs `Model` Distinction**

Understanding the difference between these two is vital for any MVC developer:

- **`@model` (Lowercase):** This is a **declaration**. It tells the View exactly what type of "package" to expect from the Controller. You use it only once at the top of the file to define the schema.
- **`Model` (Uppercase):** This is a **property**. It contains the actual data (the "contents" of the package). Whenever you want to loop through or print your data, you must use the uppercase `Model`.

### **Data Mapping**
No matter what variable name you use in your Controller (e.g., `var list = ...`), once you pass it into `return View(list)`, it becomes **`Model`** inside your `.cshtml` file. The ASP.NET Core framework handles this mapping automatically behind the scenes.

---

# 🛠 How to Run the Project

1. Ensure you have the **.NET 10 SDK** installed.
2. Navigate to the project root directory:
   ```bash
   cd What_Is_MVC
   ```
3. Run the application:
   ```bash
   dotnet run
   ```
4. Access the product list page via:
   `{BASE_URL}/Product`

---

📌 **Key Takeaways:**

- **Models** handle the data structure.
- **Views** handle the display logic (HTML/Razor).
- **Controllers** handle the communication and routing.
- The separation of concerns makes the code easier to **test** and **maintain**.

🚀 For further details, refer to [Microsoft's official ASP.NET Core MVC documentation](https://learn.microsoft.com/en-us/aspnet/mvc)!
