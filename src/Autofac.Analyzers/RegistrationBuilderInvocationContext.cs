// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Autofac.Analyzers;

/// <summary>
/// Describes a call made on a registration builder.
/// </summary>
public class RegistrationBuilderInvocationContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RegistrationBuilderInvocationContext"/> class.
    /// </summary>
    /// <param name="invokedMethod">
    /// The method that was invoked.
    /// </param>
    /// <param name="invocation">
    /// The invocation syntax.
    /// </param>
    public RegistrationBuilderInvocationContext(IMethodSymbol invokedMethod, InvocationExpressionSyntax invocation)
    {
        InvokedMethod = invokedMethod;
        Invocation = invocation;
    }

    /// <summary>
    /// Gets the method that was invoked.
    /// </summary>
    public IMethodSymbol InvokedMethod
    {
        get;
    }

    /// <summary>
    /// Gets the invocation syntax.
    /// </summary>
    public InvocationExpressionSyntax Invocation
    {
        get;
    }
}
