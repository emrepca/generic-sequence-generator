# Generic Sequence Generators

Your task is to design and implement a class library for generating sequences in a flexible and reusable manner. To achieve this, you will create an `interface`, an `abstract class`, and a `specific` sequence generator implementations.

### 1. Generator Sequence Generator: `ISequenceGenerator<T>` interface

- Create a generic interface `ISequenceGenerator<T>`.
- Define the following properties:
    - `Previous` of type `T`, representing the previous element in the sequence.
    - `Current` of type `T`, representing the current element in the sequence.
    - `Next` of type `T`, representing the next element in the sequence.

### 2. Generator Sequence Generator: `SequenceGenerator<T>` abstract class

- Create an abstract class `SequenceGenerator<T>` that implements the `ISequenceGenerator<T>` interface.
- Provide a constructor that takes in initial values for `Previous` and `Current`. Inside the constructor, set the initial values and initialize any necessary variables.
- Implement the properties `Previous` and `Current` with appropriate accessors.
- Define a public property `Count`, representing the number of elements generated in the sequence. The property should have a public getter and a private setter.
- Define an abstract method called `GetNext()` that returns an element of type `T` of the specific sequence.

### 3. Fibonacci Sequence Generator: `FibonacciSequenceGenerator` class

- Create a class called `FibonacciSequenceGenerator` that inherits from `SequenceGenerator<int>`.
- Create a constructor for `FibonacciSequenceGenerator` that takes in the initial previous and current values.
- Implement the `GetNext()` method to generate the next Fibonacci number based on the previous and current values. The Fibonacci sequence starts with two initial values (e.g., 0 and 1), and each subsequent number is the sum of the previous two.

### 4. Integer Sequence Generator: `IntegerSequenceGenerator` class
- Create a class called `IntegerSequenceGenerator` that inherits from `SequenceGenerator<int>`.
- Create a constructor for `IntegerSequenceGenerator` that takes in the initial previous and current values.
- Implement the `GetNext()` method to generate the elements of the sequence based the following rule:

  $`x_1 = 1, x_2 = 2, x_{n + 1} = 6 x_n - 8 x_{n - 1}, n = 2, 3, ... ,`$ where `T` - `integer`;

Data for tests: { 1, 2, 4, 8, 16, 32, 64, 128, 256, 512 }, ,` n = 10`

### 5. Double Sequence Generator: `DoubleSequenceGenerator` class
- Create a class called `DoubleSequenceGenerator` that inherits from `SequenceGenerator<int>`.
- Create a constructor for `DoubleSequenceGenerator` that takes in the initial previous and current values.
- Implement the `GetNext()` method to generate the elements of the sequence based the following rule:

  $`x_1 = 1, x_2 = 2, x_{n + 1} = x_n +  x_{n - 1} / x_{n}, n = 2, 3, ...,`$ where `T` - `double`.

Data for tests: {1, 2, 2.5, 3.3, 4.05757575757576, 4.87086926018965, 5.70389834408211, 6.55785277425587, 7.42763417076325, 8.31053343902137},` n = 10`

### 6. Char Sequence Generator: `CharSequenceGenerator` class
- Create a class called `CharSequenceGenerator` that inherits from `SequenceGenerator<int>`.
- Create a constructor for `CharSequenceGenerator` that takes in the initial previous and current values.
- Implement the `GetNext()` method to generate the elements of the sequence based the following rule:

  $`x_{n + 1} = (x_n +  x_{n - 1}) % 26 + 'A', n = 2, 3, ...,`$ where `T` - `char`.

Data for tests: {'A', 'B', 'B', 'C', 'D', 'F', 'I', 'N', 'V', 'I'},` n = 10`

### 7. Generic Sequence Generator With Delegate: `DelegateSequenceGenerator` class

- Using a delegate type to implement a generalized generator of the `n`-first members of a sequence specified by a recurrent formula for elements of type `T` according to the rule

  $`x_1 = a, x_2 = b, x_{n+1}=f(x_n, x_{n - 1}), n = 2, 3, ...`$
