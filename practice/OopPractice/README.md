Encapsulation: The Dvd class hides its data inside private fields or private set properties so outside code cannot change it directly. Instead, Dvd uses its own methods or checks to update values safely. That way, bad or invalid data cannot sneak in and break the object.

Inheritance: Dvd builds on a parent item class so it gets shared fields and behavior for free. It does not have to copy the same basic code again. On top of the parent class, Dvd adds its own DVD-specific details.

Polymorphism: Because Dvd comes from the same parent type as other items, a list of items can treat a Dvd the same way as anything else. When code calls a shared or overridden method, C# runs Dvd's version automatically. You do not need messy if or switch checks for each type.

Abstraction: Dvd and its parent class give simple public methods and properties to use, while hiding the messy work inside. Code that uses Dvd only needs to know what it can do, not how the code works behind the scenes.