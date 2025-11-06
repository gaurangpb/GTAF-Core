using System;

namespace Framework.Core.Attributes;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class AdoTestCaseAttribute : Attribute
{
    public int TestCaseId { get; }
    public int? TestPointId { get; set; }

    public AdoTestCaseAttribute(int testCaseId)
    {
        TestCaseId = testCaseId;
    }
}

