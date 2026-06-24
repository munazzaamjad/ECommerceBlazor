# NexShop — Blazor Server E-Commerce Assignment

## Requirements
- .NET 8 SDK installed ([download here](https://dotnet.microsoft.com/download/dotnet/8.0))

## How to Run

1. **Extract** the zip file
2. **Open terminal** in the `ECommerceBlazor` folder
3. **Run** the following command:

```bash
dotnet run
```

4. Open your browser and go to: **https://localhost:5001** or **http://localhost:5000**

---

## Assignment Features Implemented

| Feature | Status |
|---|---|
| Bootstrap Navbar with Home & Orders links | ✅ |
| Home page with responsive Bootstrap grid of product cards | ✅ |
| Product image, name, price on each card | ✅ |
| "Order Now" button navigates to OrderForm | ✅ |
| OrderForm with @bind for Name, Address, Contact, Quantity | ✅ |
| Read-only product name & price on OrderForm | ✅ |
| "Place Order" saves via OrderService & navigates to OrderConfirmed | ✅ |
| OrderConfirmed shows product name, quantity, total price | ✅ |
| "Thank you for your order!" message | ✅ |
| "Back to Home" button | ✅ |
| ProductService (scoped) with GetProducts() & GetProductById() | ✅ |
| OrderService (scoped) with PlaceOrder() & GetLastOrder() | ✅ |
| Both services registered as Scoped in Program.cs | ✅ |

## Project Structure

```
ECommerceBlazor/
├── Models/
│   ├── Product.cs
│   └── Order.cs
├── Services/
│   ├── ProductService.cs
│   └── OrderService.cs
├── Pages/
│   ├── _Host.cshtml
│   ├── _Layout.cshtml
│   ├── Home.razor
│   ├── OrderForm.razor
│   ├── OrderConfirmed.razor
│   └── Orders.razor
├── Shared/
│   └── MainLayout.razor
├── wwwroot/
│   └── css/
│       └── app.css
├── App.razor
├── _Imports.razor
├── Program.cs
└── ECommerceBlazor.csproj
```
