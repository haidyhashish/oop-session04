# Part 01: Theoretical Questions

## Q1

**a) What is abstraction?**

Abstraction means showing what an object does and hiding how it does it. In C# it is done with abstract classes and interfaces. For example, the code calls `CalculateInsurance()` without knowing the percentage each shipment uses.

**b) Why is it one of the four pillars?**

It reduces complexity and coupling. Code depends on a contract instead of a specific class, so implementations can change and new types can be added with little change to existing code. The other three pillars are encapsulation, inheritance and polymorphism.

## Q2

**a) Abstract class vs. interface**

| Abstract class | Interface |
|---|---|
| Can hold fields and constructors | No instance fields or instance constructors |
| Mixes abstract and implemented members | Mainly a contract (C# 8 also allows default implementations) |
| A class inherits only one | A class can implement many |
| Models an "is a" relationship | Models a "can do" ability |

Neither can be instantiated directly.

**b) When to choose an interface**

Choose an interface when unrelated classes need the same ability, when a class needs several abilities, or when there is no shared state or code to inherit.

**c)** A class cannot inherit from more than one class, abstract or not. It can implement multiple interfaces.
