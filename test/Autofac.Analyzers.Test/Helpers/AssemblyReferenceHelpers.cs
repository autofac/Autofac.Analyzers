// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.CodeAnalysis;

namespace Autofac.Analyzers.Test.Helpers;

internal class AssemblyReferenceHelpers
{
    internal static readonly MetadataReference AutofacReference = MetadataReference.CreateFromFile(typeof(ContainerBuilder).Assembly.Location);
}
