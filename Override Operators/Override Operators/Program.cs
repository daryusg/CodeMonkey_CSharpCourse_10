namespace Override_Operators
{
    //Override Operators

    internal class Program
    {
        static void Main(string[] args)
        {
            ResourceAmount resourceAmount1 = new(ResourceType.Wood, 5);
            ResourceAmount resourceAmount2 = new(ResourceType.Wood, 12);
            ResourceAmount resourceAmount1plus2 = resourceAmount1 + resourceAmount2; //prior to + operator override: CS0019 Operator '+' cannot be applied to operands of type 'Program.ResourceAmount' and 'Program.ResourceAmount'
            Console.WriteLine($"{nameof(resourceAmount1plus2)}: {resourceAmount1plus2}");
            ResourceAmount resourceAmount1minus2 = resourceAmount1 - resourceAmount2;
            Console.WriteLine($"{nameof(resourceAmount1minus2)}: {resourceAmount1minus2}");

            ResourceAmount resourceAmount3 = new(ResourceType.Stone, 13);
            ResourceAmount resourceAmount4 = new(ResourceType.Stone, 13);
            Console.WriteLine($"{nameof(resourceAmount3)} == {nameof(resourceAmount4)}: {resourceAmount3 == resourceAmount4}"); //prior to == operator override: False

            Console.WriteLine($"{nameof(resourceAmount3)}.Equals({nameof(resourceAmount4)}): {resourceAmount3.Equals(resourceAmount4)}");

            Console.WriteLine($"{nameof(resourceAmount3)}.GetHashCode(): {resourceAmount3.GetHashCode()}. {nameof(resourceAmount4)}.GetHashCode(): {resourceAmount4.GetHashCode()}");

            List<ResourceAmount> resourceAmountList = new List<ResourceAmount>
            {
                new ResourceAmount{ResourceType = ResourceType.Gold, Amount = 12},
                new ResourceAmount{ResourceType = ResourceType.Stone, Amount = 13}
            };
            Console.WriteLine($"Contains ResourceAmount with Gold and 12: {resourceAmountList.Contains(new ResourceAmount { ResourceType = ResourceType.Gold, Amount = 12 })}");
            Console.WriteLine($"Contains ResourceAmount with Gold and 14: {resourceAmountList.Contains(new ResourceAmount { ResourceType = ResourceType.Gold, Amount = 14 })}");
        }

        public enum ResourceType
        {
            Wood,
            Stone,
            Gold
        }

        internal class ResourceAmount : IEquatable<ResourceAmount>
        {
            public ResourceType ResourceType { get; set; }
            public int Amount { get; set; }
            public ResourceAmount() { }
            public ResourceAmount(ResourceType resourceType, int amount)
            {
                ResourceType = resourceType;
                Amount = amount;
            }
            //Override the + operator to add two ResourceAmount objects
            public static ResourceAmount operator +(ResourceAmount a, ResourceAmount b)
            {
                if (a.ResourceType != b.ResourceType)
                {
                    throw new InvalidOperationException("Cannot add different resource types.");
                }
                return new ResourceAmount(a.ResourceType, a.Amount + b.Amount);
            }
            //Override the - operator to subtract two ResourceAmount objects
            public static ResourceAmount operator -(ResourceAmount a, ResourceAmount b)
            {
                if (a.ResourceType != b.ResourceType)
                {
                    throw new InvalidOperationException("Cannot subtract different resource types.");
                }
                return new ResourceAmount(a.ResourceType, a.Amount - b.Amount);
            }
            //Override the == operator to compare two ResourceAmount objects
            public static bool operator ==(ResourceAmount a, ResourceAmount b)
            {
                return a.ResourceType == b.ResourceType && a.Amount == b.Amount;
            }
            //Override the != operator to compare two ResourceAmount objects
            public static bool operator !=(ResourceAmount a, ResourceAmount b)
            {
                return !(a == b);
            }
            //Override the ToString method for better readability
            public override string ToString()
            {
                return $"{ResourceType}: {Amount}";
            }

            //right-click on the class name and select "Generate Equals(object) and GetHashCode()" to generate the following code:
            //public override bool Equals(object? obj)
            //{
            //    return obj is ResourceAmount amount &&
            //           ResourceType == amount.ResourceType &&
            //           Amount == amount.Amount;
            //}

            //public override int GetHashCode()
            //{
            //    return HashCode.Combine(ResourceType, Amount);
            //}

            //right-click on the class name and select "Override object.Equals" to generate the following code:
            //public override bool Equals(object obj) //CS8765 Nullability of type of parameter 'obj' doesn't match overridden member (possibly because of nullability attributes).
            public override bool Equals(object? obj)
            {
                if (ReferenceEquals(this, obj))
                    return true;

                if (ReferenceEquals(obj, null))
                    return false;

                if(obj is ResourceAmount)
                    return this == (ResourceAmount)obj;

                return false;
            }

            //right-click on the class name and select "Override object.GetHashCode" to generate the following code:
            public override int GetHashCode()
            {
                return HashCode.Combine(ResourceType, Amount);
            }

            //right-click on the class name and select "Implement interface" to generate the following code:
            public bool Equals(ResourceAmount? other)
            {
                if (ReferenceEquals(other, null))
                    return false;

                return this == other;
            }
        }
    }
}
