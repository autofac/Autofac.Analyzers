// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Collections;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Autofac.Analyzers;

/// <summary>
/// Provides access to a registration and the calls chained onto it.
/// </summary>
public sealed class RegistrationSyntaxContext
{
    private readonly SyntaxNodeAnalysisContext _analysisContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="RegistrationSyntaxContext"/> class.
    /// </summary>
    /// <param name="nodeContext">
    /// The analysis context for the registration call.
    /// </param>
    /// <param name="methodSymbol">
    /// The method that starts the registration.
    /// </param>
    /// <param name="invocation">
    /// The syntax of the call that starts the registration.
    /// </param>
    /// <param name="types">
    /// The Autofac types in the compilation.
    /// </param>
    public RegistrationSyntaxContext(SyntaxNodeAnalysisContext nodeContext, IMethodSymbol methodSymbol, InvocationExpressionSyntax invocation, AutofacTypeContext types)
    {
        this._analysisContext = nodeContext;
        this.RootRegistrationMethod = methodSymbol;
        RootInvocationSyntax = invocation;
        AutofacTypes = types;
        BuilderCalls = new EnumerableRegistrationCalls(this);
    }

    /// <summary>
    /// Gets the semantic model for the registration.
    /// </summary>
    public SemanticModel SemanticModel => _analysisContext.SemanticModel;

    /// <summary>
    /// Gets the token that signals analysis cancellation.
    /// </summary>
    public CancellationToken CancellationToken => _analysisContext.CancellationToken;

    /// <summary>
    /// Gets the method that starts the registration.
    /// </summary>
    public IMethodSymbol RootRegistrationMethod
    {
        get;
    }

    /// <summary>
    /// Gets the syntax of the call that starts the registration.
    /// </summary>
    public InvocationExpressionSyntax RootInvocationSyntax
    {
        get;
    }

    /// <summary>
    /// Gets the Autofac types in the compilation.
    /// </summary>
    public AutofacTypeContext AutofacTypes
    {
        get;
    }

    /// <summary>
    /// Gets the calls chained onto the registration.
    /// </summary>
    public IEnumerable<RegistrationBuilderInvocationContext> BuilderCalls
    {
        get;
    }

    /// <summary>
    /// Reports a diagnostic.
    /// </summary>
    /// <param name="diagnostic">
    /// The diagnostic to report.
    /// </param>
    public void ReportDiagnostic(Diagnostic diagnostic)
    {
        _analysisContext.ReportDiagnostic(diagnostic);
    }

    /// <summary>
    /// Gets the location of the registration.
    /// </summary>
    /// <returns>
    /// The location of the call that starts the registration.
    /// </returns>
    public Location GetRegistrationLocation()
    {
        return RootInvocationSyntax.GetLocation();
    }

    private sealed class EnumerableRegistrationCalls : IEnumerable<RegistrationBuilderInvocationContext>
    {
        private readonly RegistrationSyntaxContext _registrationSyntaxContext;

        public EnumerableRegistrationCalls(RegistrationSyntaxContext registrationSyntaxContext)
        {
            _registrationSyntaxContext = registrationSyntaxContext;
        }

        public IEnumerator<RegistrationBuilderInvocationContext> GetEnumerator()
        {
            return new RegistrationBuilderExpressionEnumerator(_registrationSyntaxContext);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return new RegistrationBuilderExpressionEnumerator(_registrationSyntaxContext);
        }
    }
}
