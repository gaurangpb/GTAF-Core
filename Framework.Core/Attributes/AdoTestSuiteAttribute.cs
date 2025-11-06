using System;

namespace Framework.Core.Attributes;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class AdoTestSuiteAttribute : Attribute
{
    public int TestSuiteId { get; }

    public AdoTestSuiteAttribute(int testSuiteId)
    {
        TestSuiteId = testSuiteId;
    }
}

