using System;
using System.Collections.Specialized;
using System.Reflection;
using MiniHttpServer.Framework.Handlers;

namespace MiniHttpServer.Framework.UnitTests.Handlers
{
    [TestClass]
    public class RequestParamsBinderTests
    {
        private enum Role
        {
            User,
            Admin
        }

        private class SampleController
        {
            public void Action(int number, string name, bool? active, Role role)
            {
            }
        }

        private static ParameterInfo[] GetActionParameters()
        {
            return typeof(SampleController)
                .GetMethod(nameof(SampleController.Action))!
                .GetParameters();
        }

        [TestMethod]
        public void ParseQuery_QueryStringValues_ReturnsValues()
        {
            var query = new NameValueCollection
            {
                { "number", "25" },
                { "name", "Alex" }
            };

            Dictionary<string, string> values = RequestParamsBinder.ParseQuery(query);

            Assert.AreEqual("25", values["number"]);
            Assert.AreEqual("Alex", values["name"]);
        }

        [TestMethod]
        public void ParseQuery_WhenQueryIsEmpty_ReturnsEmptyDictionary()
        {
            var query = new NameValueCollection();

            Dictionary<string, string> values = RequestParamsBinder.ParseQuery(query);

            Assert.IsEmpty(values);
        }

        [TestMethod]
        public void BindParameters_ValidQueryValues_BindsArguments()
        {
            var values = new Dictionary<string, string>
            {
                ["number"] = "25",
                ["name"] = "Alex",
                ["active"] = "true",
                ["role"] = "Admin"
            };

            ParameterBinding binding = RequestParamsBinder.BindParameters(GetActionParameters(), values);

            Assert.IsNull(binding.Error);
            Assert.AreEqual(25, binding.Arguments[0]);
            Assert.AreEqual("Alex", binding.Arguments[1]);
            Assert.IsTrue((bool)binding.Arguments[2]!);
            Assert.AreEqual(Role.Admin, binding.Arguments[3]);
        }

        [TestMethod]
        public void ParseFormUrlEncoded_BodyPairs_ReturnsDecodedValues()
        {
            string body = "number=42&name=Alex%20Ivanov&city=New+York";

            Dictionary<string, string> values = RequestParamsBinder.ParseFormUrlEncoded(body);

            Assert.AreEqual("42", values["number"]);
            Assert.AreEqual("Alex Ivanov", values["name"]);
            Assert.AreEqual("New York", values["city"]);
        }

        [TestMethod]
        public void ParseFormUrlEncoded_WhenBodyIsEmpty_ReturnsEmptyDictionary()
        {
            string body = "";

            Dictionary<string, string> values = RequestParamsBinder.ParseFormUrlEncoded(body);

            Assert.IsEmpty(values);
        }

        [TestMethod]
        public void BindParameters_ValidBodyValues_BindsArguments()
        {
            var values = new Dictionary<string, string>
            {
                ["number"] = "7",
                ["name"] = "Maria",
                ["role"] = "user"
            };

            ParameterBinding binding = RequestParamsBinder.BindParameters(GetActionParameters(), values);

            Assert.IsNull(binding.Error);
            Assert.AreEqual(7, binding.Arguments[0]);
            Assert.AreEqual("Maria", binding.Arguments[1]);
        }

        [TestMethod]
        public void ConvertValue_ValidInteger_ReturnsInt32()
        {
            object? value = RequestParamsBinder.ConvertValue("25", typeof(int));

            Assert.AreEqual(25, value);
        }

        [TestMethod]
        public void ConvertValue_ValidString_ReturnsSameString()
        {
            object? value = RequestParamsBinder.ConvertValue("Alex", typeof(string));

            Assert.AreEqual("Alex", value);
        }

        [TestMethod]
        public void ConvertValue_ValidEnum_ReturnsEnumValue()
        {
            object? value = RequestParamsBinder.ConvertValue("Admin", typeof(Role));

            Assert.AreEqual(Role.Admin, value);
        }

        [TestMethod]
        public void ConvertValue_NullableType_ReturnsTypedValue()
        {
            object? value = RequestParamsBinder.ConvertValue("true", typeof(bool?));

            Assert.IsTrue((bool)value!);
        }

        [TestMethod]
        public void ConvertValue_InvalidInteger_ThrowsFormatException()
        {
            Exception exception = Assert.ThrowsExactly<FormatException>(() => RequestParamsBinder.ConvertValue("abc", typeof(int)));

            Assert.IsNotNull(exception);
        }

        [TestMethod]
        public void ConvertValue_UnknownEnumValue_ThrowsArgumentException()
        {
            Exception exception = Assert.ThrowsExactly<ArgumentException>(() => RequestParamsBinder.ConvertValue("UnknownRole", typeof(Role)));

            Assert.IsNotNull(exception);
        }

        [TestMethod]
        public void BindParameters_InvalidValue_ReturnsError()
        {
            var values = new Dictionary<string, string>
            {
                ["number"] = "abc"
            };

            ParameterBinding binding = RequestParamsBinder.BindParameters(GetActionParameters(), values);

            Assert.IsNotNull(binding.Error);
            Assert.Contains("number", binding.Error);
        }

        [TestMethod]
        public void BindParameters_MissingRequiredValueType_ReturnsError()
        {
            var values = new Dictionary<string, string>
            {
                ["name"] = "Alex"
            };

            ParameterBinding binding = RequestParamsBinder.BindParameters(GetActionParameters(), values);

            Assert.IsNotNull(binding.Error);
            Assert.Contains("number", binding.Error);
        }

        [TestMethod]
        public void BindParameters_MissingStringParameter_UsesDefaultValue()
        {
            var values = new Dictionary<string, string>
            {
                ["number"] = "1",
                ["role"] = "Admin"
            };

            ParameterBinding binding = RequestParamsBinder.BindParameters(GetActionParameters(), values);

            Assert.IsNull(binding.Error);
            Assert.IsEmpty((string)binding.Arguments[1]!);
        }

        [TestMethod]
        public void BindParameters_MissingNullableParameter_UsesNull()
        {
            var values = new Dictionary<string, string>
            {
                ["number"] = "1",
                ["role"] = "Admin"
            };

            ParameterBinding binding = RequestParamsBinder.BindParameters(GetActionParameters(), values);

            Assert.IsNull(binding.Error);
            Assert.IsNull(binding.Arguments[2]);
        }
    }
}
