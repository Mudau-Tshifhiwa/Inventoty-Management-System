

Readme · MD
Inventory Manager (C# Console Application)
A console-based inventory management system written in C# during my first year of study. The program loads inventory items from a text file, builds a sorted index of item numbers, and lets the user add, delete, update, search and display items through a simple menu.

The main goal of the project was to practise object-oriented programming, file handling, and classic searching and sorting algorithms.

Features
Load inventory data from a text file on start-up
Add a new inventory item
Delete an inventory item
Update the quantity of an item
Calculate the total value of an item (quantity × unit price)
Display all inventory items
Display all index objects
Display the details of a specific item
Find the item with the highest unit price
Concepts Demonstrated
Classes and objects: each part of the system is its own class
File I/O: reading comma-delimited data with StreamReader
Index structure: a separate list that maps item numbers to positions in the inventory list
Searching: linear search (unsorted index) and binary search (sorted index), chosen automatically
Sorting: insertion sort to sort the index, plus sorted insertion for new entries
Collections: ArrayList with casting
Input handling: menu-driven console interface with switch statements
Project Structure
File	Description
Program.cs	Entry point. Displays the menu and handles user input and options.
InventoryItem.cs	Represents a single item (item number, name, quantity, unit price).
InventoryManager.cs	Stores the items, reads the data file, builds the index, and performs inventory operations.
Index.cs	Represents one index entry (item number and its position in the inventory list).
IndexList.cs	Manages the list of index objects, including sorting and searching.
How It Works
On start-up, InventoryManager reads InventoryData.txt and stores each line as an InventoryItem.
BuildIndex creates an Index object for every item and sorts the index by item number.
When searching, IndexList uses binary search if the index is sorted, otherwise linear search.
The index gives the position of the item in the inventory list, so items can be found without scanning the whole inventory.
Data File Format
The program expects a file named InventoryData.txt with one item per line, in this format:

itemNo,name,quantity,unitPrice
Example:

101,Hammer,25,89.99
102,Screwdriver,40,45.50
103,Paint Bucket,12,210.00
Item names should not contain commas, since commas are used as the delimiter.

The file must be in the same folder as the compiled executable (for example bin/Debug). In Visual Studio, set the file's Copy to Output Directory property to Copy if newer.

Getting Started
Requirements
Visual Studio (or any C# compiler)
.NET Framework / .NET SDK that supports C# console applications
Run
Clone the repository:
bash
   git clone https://github.com/<your-username>/<your-repo-name>.git
Open the solution in Visual Studio.
Add InventoryData.txt to the project (see above).
Press F5 to build and run.
Menu
Choose one of the following options:
1. Add a new inventory item
2. Delete an inventory item
3. Update inventory item quantity
4. Calculate inventory value
5. Display all inventory items
6. Display All index objects
7. Display specific item details.
8. Display Item with highest unit price.
9. Quit

License
This project was created for educational purposes.


