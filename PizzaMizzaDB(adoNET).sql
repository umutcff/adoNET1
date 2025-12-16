create Database PizzaMizzaDB

use PizzaMizzaDB

create Table Pizzas(
ID int primary key identity,
[Name] nvarchar(64) not null unique,
Price decimal(5,2),
IngredientCount int
)
insert into Pizzas
values('Margarita',12,3)

select * from Pizzas

insert into Pizzas
values('Pepperoni',14,5),
('Chicken-Spicy',16,7)
