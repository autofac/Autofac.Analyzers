// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.CodeAnalysis;

namespace Autofac.Analyzers;

/// <summary>
/// Lazily resolves the Autofac types that analyzers need from a compilation.
/// </summary>
public sealed class AutofacTypeContext
{
    private const string ContainerBuilderName = "Autofac.ContainerBuilder";
    private const string RegistrationExtensionsName = "Autofac.RegistrationExtensions";
    private const string RegistrationBuilderInterfaceName = "Autofac.Builder.IRegistrationBuilder`3";

    private readonly Lazy<INamedTypeSymbol> _containerBuilderType;
    private readonly Lazy<INamedTypeSymbol> _registrationExtensionsType;
    private readonly Lazy<INamedTypeSymbol> _registrationBuilderInterface;
    private readonly Lazy<IModuleSymbol> _autofacModule;

    /// <summary>
    /// Initializes a new instance of the <see cref="AutofacTypeContext"/> class.
    /// </summary>
    /// <param name="compileContext">
    /// The compilation used to look up Autofac types.
    /// </param>
    public AutofacTypeContext(Compilation compileContext)
    {
        _containerBuilderType = new Lazy<INamedTypeSymbol>(() => compileContext.GetTypeByMetadataName(ContainerBuilderName));
        _registrationExtensionsType = new Lazy<INamedTypeSymbol>(() => compileContext.GetTypeByMetadataName(RegistrationExtensionsName));
        _registrationBuilderInterface = new Lazy<INamedTypeSymbol>(() => compileContext.GetTypeByMetadataName(RegistrationBuilderInterfaceName));
        _autofacModule = new Lazy<IModuleSymbol>(() => ContainerBuilder.ContainingModule);
    }

    /// <summary>
    /// Gets the <c>ContainerBuilder</c> type, or <see langword="null"/> if the compilation does not reference Autofac.
    /// </summary>
    public INamedTypeSymbol ContainerBuilder => _containerBuilderType.Value;

    /// <summary>
    /// Gets the <c>RegistrationExtensions</c> type, or <see langword="null"/> if the compilation does not reference Autofac.
    /// </summary>
    public INamedTypeSymbol RegistrationExtensions => _registrationExtensionsType.Value;

    /// <summary>
    /// Gets the <c>IRegistrationBuilder&lt;,,&gt;</c> interface, or <see langword="null"/> if the compilation does not reference Autofac.
    /// </summary>
    public INamedTypeSymbol RegistrationBuilderInterface => _registrationBuilderInterface.Value;

    /// <summary>
    /// Gets the module that contains the Autofac assembly.
    /// </summary>
    public IModuleSymbol AutofacModule => _autofacModule.Value;
}
