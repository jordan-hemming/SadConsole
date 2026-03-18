using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SadConsole.Components;
using SadConsole.Serialization;
using SadRogue.Primitives;

namespace SadConsole.Tests
{
    // ---------------------------------------------------------------------------
    // Component1 is an app-defined IComponent subtype. In a NativeAOT application
    // the host app must register every custom type it wants to round-trip through
    // the serializer. The test demonstrates that pattern: build custom options that
    // add Component1 to IComponent's polymorphic discriminator table.
    // ---------------------------------------------------------------------------
    internal class Component1 : LogicComponent
    {
        public string Name { get; set; } = string.Empty;

        public override void Render(IScreenObject host, TimeSpan delta) => throw new NotImplementedException();
        public override void Update(IScreenObject host, TimeSpan delta) => throw new NotImplementedException();
    }

    // ---------------------------------------------------------------------------
    // App-side serializer context covering app-specific types.
    // ---------------------------------------------------------------------------
    [JsonSerializable(typeof(Component1))]
    internal partial class TestJsonContext : JsonSerializerContext { }

    [TestClass]
    public class Serialization
    {
        /// <summary>
        /// Creates serializer options for app code that has custom IComponent types.
        /// Uses a TypeInfoResolver modifier to add Component1 to IComponent's
        /// polymorphic derived-type list — the NativeAOT-compatible way to extend
        /// the library's polymorphism contract from outside the library.
        /// </summary>
        private static JsonSerializerOptions CreateTestOptions()
        {
            var options = SadConsoleJsonContext.CreateOptions();

            // Combine SadConsole's built-in context with the test context (which knows
            // about Component1), then apply a modifier that injects Component1 into
            // IComponent's polymorphic derived-type list. This is the NativeAOT-compatible
            // pattern for extending the library's polymorphism contract from outside.
            options.TypeInfoResolver = JsonTypeInfoResolver
                .Combine(options.TypeInfoResolver!, TestJsonContext.Default)
                .WithAddedModifier(typeInfo =>
                {
                    if (typeInfo.Type != typeof(IComponent)) return;

                    typeInfo.PolymorphismOptions ??= new JsonPolymorphismOptions
                    {
                        TypeDiscriminatorPropertyName = "$type",
                    };

                    typeInfo.PolymorphismOptions.DerivedTypes.Add(
                        new JsonDerivedType(typeof(Component1), "SadConsole.Tests.Component1"));
                });

            return options;
        }

        [TestMethod]
        public void ScreenObject_SaveLoad()
        {
            new SadConsole.Tests.BasicGameHost();

            var options = CreateTestOptions();

            ScreenObject obj = new ScreenObject();
            obj.Position = (10, 10);
            obj.IsEnabled = false;
            obj.IsVisible = false;
            obj.UseKeyboard = true;
            obj.UseMouse = false;

            ScreenObject obj2 = new ScreenObject();
            obj2.Position = (15, 2);
            obj2.IsEnabled = true;
            obj2.IsVisible = false;
            obj2.UseKeyboard = false;
            obj2.UseMouse = true;

            ScreenObject obj3 = new ScreenObject();
            obj3.Position = (44, 44);
            obj3.IsEnabled = true;
            obj3.IsVisible = false;
            obj3.UseKeyboard = false;
            obj3.UseMouse = true;

            obj.Children.Add(obj2);
            obj2.Children.Add(obj3);

            Component1 comp1 = new Component1() { Name = "component 1" };
            Component1 comp2 = new Component1() { Name = "component 2" };

            obj.SadComponents.Add(comp1);
            obj2.SadComponents.Add(comp2);

            SadConsole.Serializer.Save(obj, "test.file", false, options);
            var newObj = SadConsole.Serializer.Load<ScreenObject>("test.file", false, options);

            Assert.AreEqual(obj.Position, newObj.Position);
            Assert.AreEqual(obj.IsEnabled, newObj.IsEnabled);
            Assert.AreEqual(obj.IsVisible, newObj.IsVisible);
            Assert.AreEqual(obj.UseKeyboard, newObj.UseKeyboard);
            Assert.AreEqual(obj.UseMouse, newObj.UseMouse);
            Assert.AreEqual(obj.AbsolutePosition, newObj.AbsolutePosition);

            Assert.AreEqual(obj2.Position, newObj.Children[0].Position);
            Assert.AreEqual(obj2.IsEnabled, newObj.Children[0].IsEnabled);
            Assert.AreEqual(obj2.IsVisible, newObj.Children[0].IsVisible);
            Assert.AreEqual(obj2.UseKeyboard, newObj.Children[0].UseKeyboard);
            Assert.AreEqual(obj2.UseMouse, newObj.Children[0].UseMouse);
            Assert.AreEqual(obj2.AbsolutePosition, newObj.Children[0].AbsolutePosition);

            Assert.HasCount(obj.SadComponents.Count, newObj.SadComponents);
            Assert.HasCount(obj2.SadComponents.Count, newObj.Children[0].SadComponents);
            Assert.HasCount(obj3.SadComponents.Count, newObj.Children[0].Children[0].SadComponents);

            Assert.AreEqual(comp1.Name, ((Component1)newObj.SadComponents[0]).Name);
            Assert.AreEqual(comp2.Name, ((Component1)newObj.Children[0].SadComponents[0]).Name);

            Assert.IsInstanceOfType(newObj.Children[0], typeof(ScreenObject));
            Assert.IsInstanceOfType(newObj.SadComponents[0], typeof(Component1));
            Assert.IsInstanceOfType(newObj.Children[0].Children[0], typeof(ScreenObject));
        }

        [TestMethod]
        public void ScreenSurface_SaveLoad()
        {
            new SadConsole.Tests.BasicGameHost();

            var options = CreateTestOptions();

            Point decoratorSpot = (5, 5);
            CellDecorator decorator = new(Color.Purple, 22, Mirror.Horizontal);

            var obj = new SadConsole.ScreenSurface(10, 10);
            obj.Surface.FillWithRandomGarbage(255);
            obj.Position = (10, 10);
            obj.IsEnabled = false;
            obj.IsVisible = false;
            obj.UseKeyboard = true;
            obj.Surface.SetDecorator(decoratorSpot.X, decoratorSpot.Y, 1, decorator);
            obj.UseMouse = false;

            var obj2 = new SadConsole.ScreenSurface(20, 20);
            obj2.Surface.FillWithRandomGarbage(255);
            obj2.Position = (15, 2);
            obj2.IsEnabled = true;
            obj2.IsVisible = false;
            obj2.UseKeyboard = false;
            obj2.Surface.SetDecorator(decoratorSpot.X, decoratorSpot.Y, 1, decorator);
            obj2.UseMouse = true;

            obj.Children.Add(obj2);

            Component1 comp1 = new Component1() { Name = "component 1" };
            Component1 comp2 = new Component1() { Name = "component 2" };

            obj.SadComponents.Add(comp1);
            obj2.SadComponents.Add(comp2);

            SadConsole.Serializer.Save(obj, "test.file", false, options);
            var newObj = SadConsole.Serializer.Load<SadConsole.ScreenSurface>("test.file", false, options);

            Assert.AreEqual(obj.Position, newObj.Position);
            Assert.AreEqual(obj.IsEnabled, newObj.IsEnabled);
            Assert.AreEqual(obj.IsVisible, newObj.IsVisible);
            Assert.AreEqual(obj.UseKeyboard, newObj.UseKeyboard);
            Assert.AreEqual(obj.UseMouse, newObj.UseMouse);
            Assert.AreEqual(obj.AbsolutePosition, newObj.AbsolutePosition);
            Assert.AreEqual(obj.Surface[decoratorSpot].Decorators![0], decorator);
            Assert.IsInstanceOfType(obj.Renderer, newObj.Renderer.GetType());

            Assert.AreEqual(obj2.Position, newObj.Children[0].Position);
            Assert.AreEqual(obj2.IsEnabled, newObj.Children[0].IsEnabled);
            Assert.AreEqual(obj2.IsVisible, newObj.Children[0].IsVisible);
            Assert.AreEqual(obj2.UseKeyboard, newObj.Children[0].UseKeyboard);
            Assert.AreEqual(obj2.UseMouse, newObj.Children[0].UseMouse);
            Assert.AreEqual(obj2.AbsolutePosition, newObj.Children[0].AbsolutePosition);
            Assert.AreEqual(obj2.Surface[decoratorSpot].Decorators![0], decorator);
            Assert.IsInstanceOfType(obj2.Renderer, ((SadConsole.ScreenSurface)newObj.Children[0]).Renderer.GetType());

            for (int i = 0; i < 10; i++)
            {
                int index1 = SadConsole.GameHost.Instance.Random.Next(0, obj.Surface.Count);
                int index2 = SadConsole.GameHost.Instance.Random.Next(0, obj.Surface.Count);

                Assert.IsTrue(obj.Surface[index1].Matches(newObj.Surface[index1]));
                Assert.IsTrue(obj2.Surface[index2].Matches(((SadConsole.ScreenSurface)newObj.Children[0]).Surface[index2]));
            }

            Assert.IsInstanceOfType(newObj.Children[0], typeof(SadConsole.ScreenSurface));

            Assert.HasCount(obj.SadComponents.Count, newObj.SadComponents);
            Assert.HasCount(obj2.SadComponents.Count, newObj.Children[0].SadComponents);

            Assert.AreEqual(comp1.Name, ((Component1)newObj.SadComponents[0]).Name);
            Assert.AreEqual(comp2.Name, ((Component1)newObj.Children[0].SadComponents[0]).Name);
        }

        [TestMethod]
        public void AnimatedScreenObject_SaveLoad()
        {
            new SadConsole.Tests.BasicGameHost();

            AnimatedScreenObject animation = AnimatedScreenObject.CreateStatic(10, 10, 10, 0.5d);
            animation.Name = "Static Frames";
            animation.Center = (2, 2);
            animation.Save("test.file");
            AnimatedScreenObject animation2 = AnimatedScreenObject.Load("test.file");

            Assert.AreEqual(animation.Width, animation2.Width);
            Assert.AreEqual(animation.Height, animation2.Height);
            Assert.AreEqual(animation.Name, animation2.Name);
            Assert.HasCount(animation.Frames.Count, animation2.Frames);
            Assert.AreEqual(animation.Font?.Name, animation2.Font?.Name);
            Assert.AreEqual(animation.FontSize, animation2.FontSize);
            Assert.AreEqual(animation.Center, animation2.Center);
            Assert.AreEqual(animation.Repeat, animation2.Repeat);
            Assert.AreEqual(animation.AnimationDuration, animation2.AnimationDuration);
            Assert.AreEqual(animation.CurrentFrameIndex, animation2.CurrentFrameIndex);

            var surfaceTest = new CellSurface();

            for (int i = 0; i < animation.Frames.Count; i++)
            {
                surfaceTest.Surface_Equals(animation.Frames[i], animation2.Frames[i]);
            }
        }

        [TestMethod]
        public void Font_SerializeDeserialize()
        {
            new SadConsole.Tests.BasicGameHost();

            IFont font = SadConsole.GameHost.Instance.DefaultFont;

            var json = SadConsole.Serializer.Serialize(font);
            var restored = SadConsole.Serializer.Deserialize<SadFont>(json);

            Assert.IsNotNull(restored);
            Assert.AreEqual(font.Name, restored.Name);
        }
    }
}
