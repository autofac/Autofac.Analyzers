// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Analyzers.Test;

public class DelegateRegistrationMissingAsAnalyzerTests : BaseDiagnosticTest<DelegateRegistrationMissingAsAnalyzer>
{
    // No diagnostics expected to show up
    [Fact]
    public async Task Analyze_EmptySource()
    {
        var test = @"";

        await Verify(test);
    }

    // Diagnostic and CodeFix both triggered and checked for
    [Fact]
    public async Task Analyze_DelegateRegistrationWithoutAs()
    {
        var test = @"
    using Autofac;

    namespace MyAutofacApp
    {
        class Test
        {
            interface ITestService {}
            class TestClass {}

            void Run()
            {
                var builder = new ContainerBuilder();
                builder.Register(c => new TestClass());
            }
        }
    }";
        var expected = Diagnostic(Descriptors.Autofac1000_DelegateRegistrationNeedsAs)
                                  .WithLocation(14, 17);

        await Verify(test, expected);
    }

    [Fact]
    public async Task Analyze_DelegateRegistrationWithAs()
    {
        var test = @"
    using Autofac;

    namespace MyAutofacApp
    {
        class Test
        {
            interface ITestService {}

            class TestClass {}

            void Run()
            {
                var builder = new ContainerBuilder();
                builder.Register(c => new TestClass()).As<ITestService>();
            }
        }
    }";
        await Verify(test);
    }

    [Fact]
    public async Task Analyze_AsCalledOnStoredRegistration()
    {
        var test = @"
    using Autofac;

    namespace MyAutofacApp
    {
        class Test
        {
            interface ITestService {}

            class TestClass {}

            void Run()
            {
                var builder = new ContainerBuilder();
                var tracked = builder.Register(c => new TestClass());

                tracked = tracked.SingleInstance();

                tracked.As<ITestService>();
            }
        }
    }";
        await Verify(test);
    }

    [Fact]
    public async Task Analyze_ReassignedRegistrationFirstLacksAs()
    {
        var test = @"
    using Autofac;

    namespace MyAutofacApp
    {
        class Test
        {
            interface ITestService {}

            class TestClass {}

            void Run()
            {
                var builder = new ContainerBuilder();
                var tracked = builder.Register(c => new TestClass());

                tracked = tracked.SingleInstance();

                tracked = builder.Register(c => new TestClass());

                tracked.SingleInstance().As<ITestService>();
            }
        }
    }";

        var expected = Diagnostic(Descriptors.Autofac1000_DelegateRegistrationNeedsAs)
                                  .WithLocation(15, 31);

        await Verify(test, expected);
    }

    [Fact]
    public async Task Analyze_ReassignedRegistrationSecondLacksAs()
    {
        var test = @"
    using Autofac;

    namespace MyAutofacApp
    {
        class Test
        {
            interface ITestService {}

            class TestClass {}

            void Run()
            {
                var builder = new ContainerBuilder();
                var tracked = builder.Register(c => new TestClass()).As<ITestService>();

                tracked = tracked.SingleInstance();

                tracked = builder.Register(c => new TestClass());

                tracked.SingleInstance();
            }
        }
    }";

        var expected = Diagnostic(Descriptors.Autofac1000_DelegateRegistrationNeedsAs)
                                  .WithLocation(19, 27);

        await Verify(test, expected);
    }

    [Fact]
    public async Task Analyze_ReassignedRegistrationBothHaveAs()
    {
        var test = @"
    using Autofac;

    namespace MyAutofacApp
    {
        class Test
        {
            interface ITestService {}

            class TestClass {}

            void Run()
            {
                var builder = new ContainerBuilder();
                var tracked = builder.Register(c => new TestClass()).As<ITestService>();

                tracked = builder.Register(c => new TestClass());

                tracked.As<ITestService>();
            }
        }
    }";
        await Verify(test);
    }
}
