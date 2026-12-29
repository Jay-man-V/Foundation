//-----------------------------------------------------------------------
// <copyright file="IoCTests.cs" company="JDV Software Ltd">
//     Copyright (c) JDV Software Ltd. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System.IO;

using Microsoft.Extensions.Hosting;

using Foundation.Core;
using Foundation.Interfaces;
using Foundation.Models.App;

using Foundation.Tests.Unit.NetFramework;
using Foundation.Tests.Unit.Support;

namespace Foundation.Tests.Unit.Foundation.Core
{
    /// <summary>
    /// The Current Logged On User Tests
    /// </summary>
    public class IoCTests // Do not inherit from UnitTestBase
    {
        [SetUp]
        public void Setup()
        {
        }

        [TearDown]
        public void Teardown()
        {
        }

        [TestCase]
        public void Test_Initialise_1()
        {
            HostApplicationBuilderSettings settings = new HostApplicationBuilderSettings();

            HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(settings);

            IoC ioc = new IoC(hostApplicationBuilder.Services);
            ioc.Initialise();
        }

        [TestCase]
        public void Test_Initialise_2()
        {
            HostApplicationBuilderSettings settings = new HostApplicationBuilderSettings();

            HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(settings);

            IoC ioc = new IoC(hostApplicationBuilder.Services);
            String typeNamespace = typeof(ITransientOperation).Namespace!;
            String typeAssemblyName = typeof(ITransientOperation).Assembly.GetName().Name!;
            ioc.Initialise(typeNamespace, typeAssemblyName);
        }

        [TestCase]
        public void Test_Reset()
        {
            HostApplicationBuilderSettings settings = new HostApplicationBuilderSettings();

            HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(settings);

            IoC ioc = new IoC(hostApplicationBuilder.Services);
            ioc.Initialise();

            ioc.Reset();
        }

        [TestCase]
        public void Test_TheInstance_Null()
        {
            String errorMessage = $"{typeof(global::Foundation.Core.Core)} has not been initialised";
            InvalidOperationException actualException = Assert.Throws<InvalidOperationException>(() =>
            {
                _ = global::Foundation.Core.Core.TheInstance;
            });

            Assert.That(actualException, Is.Not.EqualTo(null));
            Assert.That(actualException.Message, Is.EqualTo(errorMessage));
        }

        [TestCase]
        public void Test_Get_Type_MenuItem()
        {
            HostApplicationBuilderSettings settings = new HostApplicationBuilderSettings();

            HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(settings);

            IoC ioc = new IoC(hostApplicationBuilder.Services);
            ioc.Initialise();
            IHost host = hostApplicationBuilder.Build();
            ioc.ServiceProvider = host.Services;

            IMenuItem menuItem = ioc.Get<IMenuItem>();

            Assert.That(menuItem, Is.Not.EqualTo(null));
        }

        [TestCase]
        public void Test_Get_Type_TransientOperation()
        {
            HostApplicationBuilderSettings settings = new HostApplicationBuilderSettings();

            HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(settings);

            IoC ioc = new IoC(hostApplicationBuilder.Services);
            ioc.Initialise();
            IHost host = hostApplicationBuilder.Build();
            ioc.ServiceProvider = host.Services;

            ITransientOperation transientOperation = ioc.Get<ITransientOperation>();

            Assert.That(transientOperation, Is.Not.EqualTo(null));
        }

        [TestCase]
        public void Test_Get_String_MenuItem()
        {
            String typeName = typeof(MenuItem).FullName!;
            String typeNamespace = typeof(MenuItem).Namespace!;
            String typeAssemblyName = typeof(MenuItem).Assembly.GetName().Name!;
            String assemblyQualifiedName = typeof(MenuItem).AssemblyQualifiedName!;

            HostApplicationBuilderSettings settings = new HostApplicationBuilderSettings();

            HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(settings);

            IoC ioc = new IoC(hostApplicationBuilder.Services);
            ioc.Initialise();
            IHost host = hostApplicationBuilder.Build();
            ioc.ServiceProvider = host.Services;

            MenuItem menuItem = ioc.Get<MenuItem>(assemblyQualifiedName);
            Assert.That(menuItem, Is.Not.EqualTo(null));
            IMenuItem menuItemInterface = menuItem;
            Assert.That(menuItemInterface, Is.Not.EqualTo(null));
            Assert.That(menuItemInterface, Is.EqualTo(menuItem));
        }

        [TestCase]
        public void Test_Get_String_TransientOperation()
        {
            String typeName = typeof(TransientOperation).FullName!;
            String typeNamespace = typeof(TransientOperation).Namespace!;
            String typeAssemblyName = typeof(TransientOperation).Assembly.GetName().Name!;
            String assemblyQualifiedName = typeof(TransientOperation).AssemblyQualifiedName!;

            HostApplicationBuilderSettings settings = new HostApplicationBuilderSettings();

            HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(settings);

            IoC ioc = new IoC(hostApplicationBuilder.Services);
            ioc.Initialise();
            IHost host = hostApplicationBuilder.Build();
            ioc.ServiceProvider = host.Services;

            TransientOperation transientOperation = ioc.Get<TransientOperation>(assemblyQualifiedName);
            Assert.That(transientOperation, Is.Not.EqualTo(null));
            ITransientOperation transientOperationInterface = transientOperation;
            Assert.That(transientOperationInterface, Is.Not.EqualTo(null));
            Assert.That(transientOperationInterface, Is.EqualTo(transientOperation));
        }

        [TestCase]
        public void Test_GetAll_IMultipleInstances()
        {
            List<String> expectedList = [typeof(MultipleInstance1).FullName!, typeof(MultipleInstance2).FullName!];

            HostApplicationBuilderSettings settings = new HostApplicationBuilderSettings();

            HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(settings);

            IoC ioc = new IoC(hostApplicationBuilder.Services);
            ioc.Initialise();
            IHost host = hostApplicationBuilder.Build();
            ioc.ServiceProvider = host.Services;

            List<IMultipleInstances> multipleInstances = ioc.GetAll<IMultipleInstances>().ToList();

            Assert.That(multipleInstances, Is.Not.EqualTo(null));
            Assert.That(multipleInstances.Count, Is.EqualTo(2));
            Assert.That(expectedList.Contains(multipleInstances[0].GetOperationType()), Is.EqualTo(true));
            Assert.That(expectedList.Contains(multipleInstances[1].GetOperationType()), Is.EqualTo(true));
        }

        [TestCase]
        public void Test_Get_String_Assembly_MenuItem()
        {
            String typeName = typeof(MenuItem).FullName!;
            String typeNamespace = typeof(MenuItem).Namespace!;
            String typeAssemblyName = typeof(MenuItem).Assembly.GetName().Name!;
            HostApplicationBuilderSettings settings = new HostApplicationBuilderSettings();

            HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(settings);

            IoC ioc = new IoC(hostApplicationBuilder.Services);
            ioc.Initialise();
            IHost host = hostApplicationBuilder.Build();
            ioc.ServiceProvider = host.Services;

            IMenuItem menuItem = ioc.Get<IMenuItem>(typeAssemblyName, typeName);

            Assert.That(menuItem, Is.Not.EqualTo(null));
        }

        [TestCase]
        public void Test_Get_String_Assembly_TransientOperation()
        {
            String typeName = typeof(TransientOperation).FullName!;
            String typeNamespace = typeof(TransientOperation).Namespace!;
            String typeAssemblyName = typeof(TransientOperation).Assembly.GetName().Name!;

            HostApplicationBuilderSettings settings = new HostApplicationBuilderSettings();

            HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(settings);

            IoC ioc = new IoC(hostApplicationBuilder.Services);
            ioc.Initialise();
            IHost host = hostApplicationBuilder.Build();
            ioc.ServiceProvider = host.Services;

            ITransientOperation transientOperation = ioc.Get<ITransientOperation>(typeAssemblyName, typeName);

            Assert.That(transientOperation, Is.Not.EqualTo(null));
        }

        [TestCase]
        public void Test_Get_Type_Exception_ServiceProviderNotInitialised()
        {
            String parameterName = "ServiceProvider";
            String errorMessage = $"IoC Service Provider has not been initialised. (Parameter '{parameterName}')";
            ArgumentNullException actualException = Assert.Throws<ArgumentNullException>(() =>
            {
                HostApplicationBuilderSettings settings = new HostApplicationBuilderSettings();

                HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(settings);

                IoC ioc = new IoC(hostApplicationBuilder.Services);
                ioc.Initialise();

                _ = ioc.Get<ITransientOperation>();
            });

            Assert.That(actualException, Is.Not.EqualTo(null));
            Assert.That(actualException.Message, Is.EqualTo(errorMessage));
            Assert.That(actualException.ParamName, Is.EqualTo(parameterName));
        }

        [TestCase]
        public void Test_Get_String_Exception_ServiceProviderNotInitialised()
        {
            String parameterName = "ServiceProvider";
            String errorMessage = $"IoC Service Provider has not been initialised. (Parameter '{parameterName}')";
            ArgumentNullException actualException = Assert.Throws<ArgumentNullException>(() =>
            {
                HostApplicationBuilderSettings settings = new HostApplicationBuilderSettings();

                HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(settings);

                IoC ioc = new IoC(hostApplicationBuilder.Services);
                ioc.Initialise();

                _ = ioc.Get<ITransientOperation>(typeof(ITransientOperation).AssemblyQualifiedName!);
            });

            Assert.That(actualException, Is.Not.EqualTo(null));
            Assert.That(actualException.Message, Is.EqualTo(errorMessage));
            Assert.That(actualException.ParamName, Is.EqualTo(parameterName));
        }

        [TestCase]
        public void Test_GetAll_Type_Exception_ServiceProviderNotInitialised()
        {
            String parameterName = "ServiceProvider";
            String errorMessage = $"IoC Service Provider has not been initialised. (Parameter '{parameterName}')";
            ArgumentNullException actualException = Assert.Throws<ArgumentNullException>(() =>
            {
                HostApplicationBuilderSettings settings = new HostApplicationBuilderSettings();

                HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(settings);

                IoC ioc = new IoC(hostApplicationBuilder.Services);
                ioc.Initialise();

                _ = ioc.GetAll<ITransientOperation>();
            });

            Assert.That(actualException, Is.Not.EqualTo(null));
            Assert.That(actualException.Message, Is.EqualTo(errorMessage));
            Assert.That(actualException.ParamName, Is.EqualTo(parameterName));
        }

        [TestCase]
        public void Test_Get_Type_Exception_UnableToGetInstance()
        {
            String typeName = $"{typeof(ITypeNotImplemented)}";
            String errorMessage = $"Unable to get instance of {typeName}";
            InvalidOperationException actualException = Assert.Throws<InvalidOperationException>(() =>
            {
                HostApplicationBuilderSettings settings = new HostApplicationBuilderSettings();

                HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(settings);

                IoC ioc = new IoC(hostApplicationBuilder.Services);
                ioc.Initialise();
                IHost host = hostApplicationBuilder.Build();
                ioc.ServiceProvider = host.Services;

                _ = ioc.Get<ITypeNotImplemented>();
            });

            Assert.That(actualException, Is.Not.EqualTo(null));
            Assert.That(actualException.Message, Is.EqualTo(errorMessage));
        }

        [TestCase]
        public void Test_Get_String_Exception_UnableToGetInstance()
        {
            String typeName = "Foundation.Tests.Unit.Support.TypeNotImplemented, Foundation.Tests.Unit, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null";
            String errorMessage = $"Unable to load assembly type: '{typeName}'";
            InvalidOperationException actualException = Assert.Throws<InvalidOperationException>(() =>
            {
                HostApplicationBuilderSettings settings = new HostApplicationBuilderSettings();

                HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(settings);

                IoC ioc = new IoC(hostApplicationBuilder.Services);
                ioc.Initialise();
                IHost host = hostApplicationBuilder.Build();
                ioc.ServiceProvider = host.Services;

                _ = ioc.Get<ITypeNotImplemented>(typeName);
            });

            Assert.That(actualException, Is.Not.EqualTo(null));
            Assert.That(actualException.Message, Is.EqualTo(errorMessage));
        }

        [TestCase]
        public void Test_Get_String_Assembly_Exception_Type()
        {
            String assemblyName = "Foundation.Tests.Unit.made.up.assembly.name";
            String assemblyType = "Foundation.Tests.Unit.Support.TransientOperation";

            HostApplicationBuilderSettings settings = new HostApplicationBuilderSettings();

            HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(settings);

            IoC ioc = new IoC(hostApplicationBuilder.Services);
            ioc.Initialise();
            IHost host = hostApplicationBuilder.Build();
            ioc.ServiceProvider = host.Services;

            String paramName = nameof(assemblyName);
            String errorMessage = $"Cannot locate the Assembly: '{assemblyName}' (Parameter '{paramName}')";
            ArgumentNullException actualException = Assert.Throws<ArgumentNullException>(() =>
            {
                _ = ioc.Get<ITransientOperation>(assemblyName, assemblyType);
            });

            Assert.That(actualException, Is.Not.EqualTo(null));
            Assert.That(actualException.Message, Is.EqualTo(errorMessage));
            Assert.That(actualException.ParamName, Is.EqualTo(paramName));
        }

        [TestCase]
        public void Test_Get_String_Assembly_Type_Exception_CannotLoadAssembly()
        {
            String assemblyName = "Foundation.Tests.Unit";
            String assemblyNameInMessage = "Foundation.Tests.Unit, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null";
            String assemblyType = "Foundation.Tests.Unit.Support.TransientOperation.made.up.type.name";

            HostApplicationBuilderSettings settings = new HostApplicationBuilderSettings();

            HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(settings);

            IoC ioc = new IoC(hostApplicationBuilder.Services);
            ioc.Initialise();
            IHost host = hostApplicationBuilder.Build();
            ioc.ServiceProvider = host.Services;

            String paramName = nameof(assemblyType);
            String errorMessage = $"Cannot load assembly type: '{assemblyType}' from the Assembly: '{assemblyNameInMessage}' (Parameter '{paramName}')";
            ArgumentNullException actualException = Assert.Throws<ArgumentNullException>(() =>
            {
                _ = ioc.Get<ITransientOperation>(assemblyName, assemblyType);
            });

            Assert.That(actualException, Is.Not.EqualTo(null));
            Assert.That(actualException.Message, Is.EqualTo(errorMessage));
            Assert.That(actualException.ParamName, Is.EqualTo(paramName));
        }

        [TestCase]
        public void Test_Get_String_Assembly_Type_Exception_CannotCreateType()
        {
            String assemblyName = "Foundation.Tests.Unit";
            String assemblyNameInMessage = "Foundation.Tests.Unit, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null";
            String assemblyType = "Foundation.Tests.Unit.Support.NonDependencyInjectionStandardClass";

            HostApplicationBuilderSettings settings = new HostApplicationBuilderSettings();

            HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(settings);

            IoC ioc = new IoC(hostApplicationBuilder.Services);
            ioc.Initialise();
            IHost host = hostApplicationBuilder.Build();
            ioc.ServiceProvider = host.Services;

            String paramName = nameof(assemblyType);
            //String errorMessage = $"Cannot load assembly type: '{assemblyType}' from the Assembly: '{assemblyNameInMessage}' (Parameter 'assemblyType')";
            String errorMessage = $"Cannot create type: '{assemblyType}' from the Assembly: '{assemblyNameInMessage}' (Parameter 'assemblyType')";
            ArgumentNullException actualException = Assert.Throws<ArgumentNullException>(() =>
            {
                _ = ioc.Get<ITransientOperation>(assemblyName, assemblyType);
            });

            Assert.That(actualException, Is.Not.EqualTo(null));
            Assert.That(actualException.Message, Is.EqualTo(errorMessage));
            Assert.That(actualException.ParamName, Is.EqualTo(paramName));
        }

        [TestCase]
        public void Test_Get_String_Loaded_Assembly_Type()
        {
            String assemblyName = "Microsoft.Data.SqlClient, Version=6.0.0.0, Culture=neutral, PublicKeyToken=23ec7fc2d6eaa4a5";
            String assemblyType = "Microsoft.Data.SqlClient.SqlClientFactory";

            HostApplicationBuilderSettings settings = new HostApplicationBuilderSettings();

            HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(settings);

            IoC ioc = new IoC(hostApplicationBuilder.Services);
            ioc.Initialise();
            IHost host = hostApplicationBuilder.Build();
            ioc.ServiceProvider = host.Services;

            Type instantiatedType = (Type)ioc.Get(assemblyName, assemblyType, true);

            Assert.That(instantiatedType, Is.Not.EqualTo(null));
        }

        [TestCase]
        public void Test_Get_String_Loaded_Assembly_Type_FileNotFoundException()
        {
            String assemblyName = "Made.up.assembly.name, Culture=neutral, PublicKeyToken=null";
            String assemblyType = "Microsoft.Data.SqlClient.SqlClientFactory";

            HostApplicationBuilderSettings settings = new HostApplicationBuilderSettings();

            HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(settings);

            IoC ioc = new IoC(hostApplicationBuilder.Services);
            ioc.Initialise();
            IHost host = hostApplicationBuilder.Build();
            ioc.ServiceProvider = host.Services;

            String errorMessage = $"Could not load file or assembly '{assemblyName}'. The system cannot find the file specified.";
            FileNotFoundException actualException = Assert.Throws<FileNotFoundException>(() =>
            {
                _ = (Type)ioc.Get(assemblyName, assemblyType, true);
            });

            Assert.That(actualException, Is.Not.EqualTo(null));
            Assert.That(actualException.Message, Is.EqualTo(errorMessage));
            Assert.That(actualException.FileName, Is.EqualTo(assemblyName));
            Assert.That(actualException.FusionLog, Is.EqualTo(null));
        }

        [TestCase]
        public void Test_Get_String_Loaded_Assembly_Type_Exception_CannotLoadType()
        {
            String assemblyName = "Microsoft.Data.SqlClient, Version=7.0.0.0, Culture=neutral, PublicKeyToken=23ec7fc2d6eaa4a5";
            String assemblyType = "Made.up.type.name";

            HostApplicationBuilderSettings settings = new HostApplicationBuilderSettings();

            HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(settings);

            IoC ioc = new IoC(hostApplicationBuilder.Services);
            ioc.Initialise();
            IHost host = hostApplicationBuilder.Build();
            ioc.ServiceProvider = host.Services;

            String paramName = nameof(assemblyType);
            String errorMessage = $"Cannot load assembly type: '{assemblyType}' from the Assembly: '{assemblyName}' (Parameter '{paramName}')";
            ArgumentNullException actualException = Assert.Throws<ArgumentNullException>(() =>
            {
                _ = ioc.Get(assemblyName, assemblyType, true);
            });

            Assert.That(actualException, Is.Not.EqualTo(null));
            Assert.That(actualException.Message, Is.EqualTo(errorMessage));
            Assert.That(actualException.ParamName, Is.EqualTo(paramName));
        }
    }
}