// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.CodeAnalysis;

using static Autofac.Analyzers.Category;
using static Microsoft.CodeAnalysis.DiagnosticSeverity;

namespace Autofac.Analyzers;

/// <summary>
/// The category a diagnostic belongs to.
/// </summary>
public enum Category
{
    /// <summary>
    /// Diagnostics about component registration.
    /// </summary>
    Registration,
}

/// <summary>
/// The diagnostic descriptors reported by the analyzers.
/// </summary>
internal static class Descriptors
{
    /// <summary>
    /// Gets the descriptor for a delegate registration that is missing a call to <c>As</c>.
    /// </summary>
    internal static DiagnosticDescriptor Autofac1000_DelegateRegistrationNeedsAs
    {
        get;
    }

    = Rule(
        "Autofac1000",
        nameof(Autofac1000_DelegateRegistrationNeedsAs),
        Registration,
        Warning);

    /// <summary>
    /// Creates a descriptor whose text comes from <c>Resources</c>.
    /// </summary>
    /// <param name="id">
    /// The diagnostic ID.
    /// </param>
    /// <param name="textName">
    /// The resource name prefix for the title and description.
    /// </param>
    /// <param name="category">
    /// The diagnostic category.
    /// </param>
    /// <param name="defaultSeverity">
    /// The default severity.
    /// </param>
    /// <returns>
    /// The descriptor.
    /// </returns>
    private static DiagnosticDescriptor Rule(string id, string textName, Category category, DiagnosticSeverity defaultSeverity)
    {
        var title = new LocalizableResourceString(textName + "_Title", Resources.ResourceManager, typeof(Resources));
        var description = new LocalizableResourceString(textName + "_Description", Resources.ResourceManager, typeof(Resources));

        // This documentation needs to be created.
        var helpLink = $"https://autofac.readthedocs.io/en/latest/rules/{id}";
        var isEnabledByDefault = true;
        return new DiagnosticDescriptor(id, title, title, category.ToString(), defaultSeverity, isEnabledByDefault, description, helpLink);
    }
}
