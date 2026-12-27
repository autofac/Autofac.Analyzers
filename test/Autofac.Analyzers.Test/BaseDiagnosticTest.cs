// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Analyzers.Test.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;

namespace Autofac.Analyzers.Test;

/// <summary>
/// Superclass of all Unit Tests for DiagnosticAnalyzers.
/// </summary>
public class BaseDiagnosticTest<TAnalyzer>
    where TAnalyzer : DiagnosticAnalyzer, new()
{
    protected DiagnosticResult Diagnostic(DiagnosticDescriptor descriptor)
    {
        return new DiagnosticResult(descriptor);
    }

    public async Task Verify(string source, params DiagnosticResult[] diagnostics)
    {
        var test = new Test
        {
            TestCode = source,
        };
        test.ExpectedDiagnostics.AddRange(diagnostics);

        await test.RunAsync();
    }

    private class Test : CSharpCodeFixTest<TAnalyzer, EmptyCodeFixProvider, DefaultVerifier>
    {
        public Test()
        {
            // Autofac's net10.0 build needs net10.0 reference assemblies to compile against.
            ReferenceAssemblies = new ReferenceAssemblies(
                "net10.0",
                new PackageIdentity("Microsoft.NETCore.App.Ref", "10.0.0"),
                Path.Combine("ref", "net10.0"));
            SolutionTransforms.Add((solution, projId) => solution.AddMetadataReference(projId, AssemblyReferenceHelpers.AutofacReference));

            // xunit diagnostics are reported in both normal and generated code
            TestBehaviors |= TestBehaviors.SkipGeneratedCodeCheck;
        }
    }
}
