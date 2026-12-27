// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Autofac.Analyzers;

/// <summary>
/// Base class for analyzers that inspect registrations made on a <c>ContainerBuilder</c>.
/// </summary>
public abstract class BaseRegistrationAnalyzer : DiagnosticAnalyzer
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BaseRegistrationAnalyzer"/> class.
    /// </summary>
    /// <param name="diagnostic">
    /// The diagnostic the analyzer reports.
    /// </param>
    protected BaseRegistrationAnalyzer(DiagnosticDescriptor diagnostic)
    {
        SupportedDiagnostics = ImmutableArray.Create(diagnostic);
    }

    /// <summary>
    /// Gets the diagnostics this analyzer supports.
    /// </summary>
    public sealed override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics
    {
        get;
    }

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();

        context.RegisterCompilationStartAction(compilationStartCtxt =>
        {
            var autofacTypeContext = new AutofacTypeContext(compilationStartCtxt.Compilation);

            compilationStartCtxt.RegisterSyntaxNodeAction(
                nodeContext =>
                {
                    var invocation = (InvocationExpressionSyntax)nodeContext.Node;

                    var symbolInfo = nodeContext.SemanticModel.GetSymbolInfo(invocation, nodeContext.CancellationToken);
                    if (symbolInfo.Symbol?.Kind != SymbolKind.Method)
                    {
                        return;
                    }

                    // We're looking for any methods where the first argument is a ContainerBuilder,
                    // or the ReducedFrom first argument.
                    var methodSymbol = (IMethodSymbol)symbolInfo.Symbol;

                    if (methodSymbol.ReducedFrom is object)
                    {
                        methodSymbol = methodSymbol.ReducedFrom;
                    }

                    if (methodSymbol.Parameters.Length > 0)
                    {
                        var firstParam = methodSymbol.Parameters[0];

                        if (firstParam.Type is INamedTypeSymbol namedSymbol &&
                        SymbolEqualityComparer.Default.Equals(namedSymbol, autofacTypeContext.ContainerBuilder))
                        {
                            // This is a registration method that jumps directly off
                            // the container builder, so we can start from here.

                            // This call is likely to be the lowest point in the call tree.
                            // The parents of this node contain the follow-on calls, and eventually
                            // the decision as to whether the result is assigned to something, or thrown away.

                            // Let's create our own context object for the registration.
                            // We will use this to allow scanning of the invocation tree.
                            var registrationContext = new RegistrationSyntaxContext(nodeContext, methodSymbol, invocation, autofacTypeContext);

                            Analyze(registrationContext);
                        }
                    }
                },
                SyntaxKind.InvocationExpression);
        });
    }

    /// <summary>
    /// Analyzes a registration that starts at a <c>ContainerBuilder</c> method call.
    /// </summary>
    /// <param name="registrationContext">
    /// The context describing the registration.
    /// </param>
    protected abstract void Analyze(RegistrationSyntaxContext registrationContext);
}
