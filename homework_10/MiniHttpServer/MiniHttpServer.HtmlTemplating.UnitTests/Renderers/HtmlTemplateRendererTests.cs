namespace MiniHttpServer.HtmlTemplating.UnitTests.Renderers
{
    [TestClass]
    public class HtmlTemplateRendererTests
    {
        private HtmlTemplateRenderer _renderer = null!;

        [TestInitialize]
        public void Initialize()
        {
            _renderer = new HtmlTemplateRenderer();
        }

        [TestMethod]
        public void RenderFromString_Property_ReplacesPlaceholder()
        {
            string template = "Hello ${user.Name}";
            var model = new { Name = "Alex" };

            string result = _renderer.RenderFromString(template, model);

            Assert.AreEqual("Hello Alex", result);
        }

        [TestMethod]
        public void RenderFromString_PropertyWithoutPrefix_ReplacesPlaceholder()
        {
            string template = "Hello ${Name}";
            var model = new { Name = "Alex" };

            string result = _renderer.RenderFromString(template, model);

            Assert.AreEqual("Hello Alex", result);
        }

        [TestMethod]
        public void RenderFromString_MultipleProperties_ReplacesAllPlaceholders()
        {
            string template = "${user.Name}, ${user.Age}";
            var model = new { Name = "Alex", Age = 20 };

            string result = _renderer.RenderFromString(template, model);

            Assert.AreEqual("Alex, 20", result);
        }

        [TestMethod]
        public void RenderFromString_SamePropertyRepeated_ReplacesEveryOccurrence()
        {
            string template = "Hi ${user.Name}! Bye, ${user.Name}!";
            var model = new { Name = "Alex" };

            string result = _renderer.RenderFromString(template, model);

            Assert.AreEqual("Hi Alex! Bye, Alex!", result);
        }

        [TestMethod]
        public void RenderFromString_NestedProperty_ReturnsNestedValue()
        {
            string template = "${user.Address.City}";
            var model = new
            {
                Address = new { City = "Stockholm" }
            };

            string result = _renderer.RenderFromString(template, model);

            Assert.AreEqual("Stockholm", result);
        }

        [TestMethod]
        public void RenderFromString_UnknownProperty_ReplacesWithEmptyString()
        {
            string template = "Hello ${user.Unknown}";
            var model = new { Name = "Alex" };

            string result = _renderer.RenderFromString(template, model);

            Assert.AreEqual("Hello ", result);
        }

        [TestMethod]
        public void RenderFromString_EmptyTemplate_ReturnsEmptyString()
        {
            string template = "";
            var model = new { Name = "Alex" };

            string result = _renderer.RenderFromString(template, model);

            Assert.AreEqual(string.Empty, result);
        }

        [TestMethod]
        public void RenderFromString_NullTemplate_ReturnsEmptyString()
        {
            string? template = null;
            var model = new { Name = "Alex" };

            string result = _renderer.RenderFromString(template!, model);

            Assert.AreEqual(string.Empty, result);
        }

        [TestMethod]
        public void RenderFromString_IfTrue_RendersIfBlock()
        {
            string template = "$if user.IsActive\nActive$endif";
            var model = new { IsActive = true };

            string result = _renderer.RenderFromString(template, model);

            Assert.AreEqual("Active", result.Trim());
        }

        [TestMethod]
        public void RenderFromString_IfFalse_SkipsIfBlock()
        {
            string template = "$if user.IsActive\nActive$endif";
            var model = new { IsActive = false };

            string result = _renderer.RenderFromString(template, model);

            Assert.AreEqual(string.Empty, result.Trim());
        }

        [TestMethod]
        public void RenderFromString_IfFalseWithElse_RendersElseBlock()
        {
            string template = "$if user.IsActive\nActive$else\nInactive$endif";
            var model = new { IsActive = false };

            string result = _renderer.RenderFromString(template, model);

            Assert.AreEqual("Inactive", result.Trim());
        }

        [TestMethod]
        public void RenderFromString_IfTrueWithElse_RendersIfBlockOnly()
        {
            string template = "$if user.IsActive\nActive$else\nInactive$endif";
            var model = new { IsActive = true };

            string result = _renderer.RenderFromString(template, model);

            Assert.AreEqual("Active", result.Trim());
        }

        [TestMethod]
        public void RenderFromString_ParenthesizedIfCondition_RendersIfBlock()
        {
            string template = "$if(IsActive)\nActive$endif";
            var model = new { IsActive = true };

            string result = _renderer.RenderFromString(template, model);

            Assert.AreEqual("Active", result.Trim());
        }

        [TestMethod]
        public void RenderFromString_NestedIf_RendersInnerBlock()
        {
            string template = "$if user.IsActive\n$if user.IsAdmin\nAdmin$endif\n$endif";
            var model = new
            {
                IsActive = true,
                IsAdmin = true
            };

            string result = _renderer.RenderFromString(template, model);

            Assert.AreEqual("Admin", result.Trim());
        }

        [TestMethod]
        public void RenderFromString_ForeachMultipleItems_RendersAllItems()
        {
            string template = "$foreach item in user.Items\n${item.Name}$endfor";
            var model = new
            {
                Items = new[]
                {
                    new { Name = "Anna" },
                    new { Name = "Alex" }
                }
            };

            string result = _renderer.RenderFromString(template, model);

            Assert.AreEqual("Anna\nAlex", result.Trim());
        }

        [TestMethod]
        public void RenderFromString_ForeachEmptyCollection_RendersNothing()
        {
            string template = "$foreach item in user.Items\n<li>${item.Name}</li>$endfor";
            var model = new
            {
                Items = Array.Empty<object>()
            };

            string result = _renderer.RenderFromString(template, model);

            Assert.AreEqual(string.Empty, result);
        }

        [TestMethod]
        public void RenderFromString_ForeachWithVarAndParentheses_RendersAllItems()
        {
            string template = "$foreach(var item in Items)\n${item.Name}$endfor";
            var model = new
            {
                Items = new[]
                {
                    new { Name = "Anna" },
                    new { Name = "Alex" }
                }
            };

            string result = _renderer.RenderFromString(template, model);

            Assert.AreEqual("Anna\nAlex", result.Trim());
        }

        [TestMethod]
        public void RenderFromString_NestedForeach_RendersAllItems()
        {
            string template = "$foreach group in user.Groups\n$foreach item in group.Items\n${item.Name},$endfor$endfor";
            var model = new
            {
                Groups = new[]
                {
                    new
                    {
                        Items = new[]
                        {
                            new { Name = "Anna" },
                            new { Name = "Alex" }
                        }
                    },
                    new
                    {
                        Items = new[]
                        {
                            new { Name = "Kate" }
                        }
                    }
                }
            };

            string result = _renderer.RenderFromString(template, model);

            Assert.AreEqual("Anna,\nAlex,\n\nKate,", result.Trim());
        }

        [TestMethod]
        public void RenderFromString_IfTrueAroundForeach_RendersAllItems()
        {
            string template = "$if user.ShowList\n$foreach item in user.Items\n<li>${item.Name}</li>$endfor\n$endif";
            var model = new
            {
                ShowList = true,
                Items = new[]
                {
                    new { Name = "Anna" },
                    new { Name = "Alex" }
                }
            };

            string result = _renderer.RenderFromString(template, model);

            Assert.AreEqual("<li>Anna</li>\n<li>Alex</li>", result.Trim());
        }

        [TestMethod]
        public void RenderFromString_IfFalseAroundForeach_RendersNothing()
        {
            string template = "$if user.ShowList\n$foreach item in user.Items\n<li>${item.Name}</li>$endfor\n$endif";
            var model = new
            {
                ShowList = false,
                Items = new[]
                {
                    new { Name = "Anna" },
                    new { Name = "Alex" }
                }
            };

            string result = _renderer.RenderFromString(template, model);

            Assert.AreEqual(string.Empty, result.Trim());
        }

        [TestMethod]
        public void RenderFromString_MissingEndif_ThrowsException()
        {
            string template = "$if user.IsActive\nActive";
            var model = new { IsActive = true };

            Exception exception = Assert.ThrowsExactly<Exception>(() => _renderer.RenderFromString(template, model));

            Assert.AreEqual("Пропущено замыкающее выражение $endif", exception.Message);
        }

        [TestMethod]
        public void RenderFromString_MissingEndfor_ThrowsException()
        {
            string template = "$foreach item in user.Items\n${item.Name}";
            var model = new
            {
                Items = new[] { new { Name = "Anna" } }
            };

            Exception exception = Assert.ThrowsExactly<Exception>(() => _renderer.RenderFromString(template, model));

            Assert.AreEqual("Пропущено замыкающее выражение $endfor", exception.Message);
        }
    }
}
