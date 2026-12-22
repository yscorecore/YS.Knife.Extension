using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using YS.Knife;
using YS.Knife.Hosting;

namespace YS.Knife.Metadata.Impl.Mvc.IntegrationTest
{
    public class MetadataServiceTest : KnifeHost
    {
        [Fact]
        public void ShouldGetMetadataService()
        {
            this.GetService<IMetadataService>()
                .Should().NotBeNull();
        }
        #region  PropertyPath
        [Fact]
        public async Task Should_GetMetadataInfo_PropertyPath()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetMetadataInfo_PropertyPath");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.PropertyPath.Should().Be("name");
        }
        [Metadata("GetMetadataInfo_PropertyPath")]
        internal class User_GetMetadataInfo_PropertyPath
        {
            public string Name { get; set; }
        }
        [Fact]
        public async Task Should_GetMetadataInfo_PropertyPath_CustomName()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetMetadataInfo_PropertyPath_CustomName");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.PropertyPath.Should().Be("name1");
        }
        [Metadata("GetMetadataInfo_PropertyPath_CustomName")]
        internal class User_GetMetadataInfo_PropertyPath_CustomName
        {
            [JsonPropertyName("name1")]
            public string Name { get; set; }
        }

        #endregion

        #region DisplayName
        [Fact]
        public async Task Should_GetMetadataInfo_DisplayName()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("User_GetMetadataInfo_DisplayName");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.DisplayName.Should().Be("Name");
        }
        [Metadata("User_GetMetadataInfo_DisplayName")]
        class User_GetMetadataInfo_DisplayName
        {
            public string Name { get; set; }
        }
        [Fact]
        public async Task Should_GetMetadataInfo_DisplayName_When_Define_DisplayNameAttribute()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("User_GetMetadataInfo_DisplayName_When_Define_DisplayNameAttribute");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.DisplayName.Should().Be("用户名");
        }
        [Metadata("User_GetMetadataInfo_DisplayName_When_Define_DisplayNameAttribute")]
        class User_GetMetadataInfo_DisplayName_When_Define_DisplayNameAttribute
        {
            [DisplayName("用户名")]
            public string Name { get; set; }
        }

        [Fact]
        public async Task Should_GetMetadataInfo_DisplayName_When_Define_DisplayAttribute()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetMetadataInfo_DisplayName_When_Define_DisplayAttribute");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.DisplayName.Should().Be("用户名");
        }


        [Metadata("GetMetadataInfo_DisplayName_When_Define_DisplayAttribute")]
        class User_GetMetadataInfo_DisplayName_When_Define_DisplayAttribute
        {
            [Display(Name = "用户名")]
            public string Name { get; set; }
        }
        [Fact]
        public async Task Should_GetMetadataInfo_DisplayName_From_DisplayAttribute_When_Define_DisplayAttribute_And_DisplayNameAttribute()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("User_GetMetadataInfo_DisplayName_From_DisplayAttribute_When_Define_DisplayAttribute_And_DisplayNameAttribute");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.DisplayName.Should().Be("from Display");
        }


        [Metadata("User_GetMetadataInfo_DisplayName_From_DisplayAttribute_When_Define_DisplayAttribute_And_DisplayNameAttribute")]
        class User_GetMetadataInfo_DisplayName_From_DisplayAttribute_When_Define_DisplayAttribute_And_DisplayNameAttribute
        {
            [DisplayName("from DisplayName")]
            [Display(Name = "from Display")]
            public string Name { get; set; }
        }



        #endregion

        #region Description
        [Fact]
        public async Task Should_GetMetadataInfo_Description_Null_When_No_Define_Any_Attribute()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetMetadataInfo_Description_Null_No_Define_Any_Attribute");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.Description.Should().BeNull();
        }
        [Metadata("GetMetadataInfo_Description_Null_No_Define_Any_Attribute")]
        internal class User_GetMetadataInfo_Description_Null_No_Define_Any_Attribute
        {
            [JsonPropertyName("name1")]
            public string Name { get; set; }
        }

        [Fact]
        public async Task Should_GetMetadataInfo_Description_When_Define_DescriptionAttribute()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetMetadataInfo_Description_When_Define_DescriptionAttribute");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.Description.Should().Be("desc1");
        }
        [Metadata("GetMetadataInfo_Description_When_Define_DescriptionAttribute")]
        internal class User_GetMetadataInfo_Description_When_Define_DescriptionAttribute
        {
            [Description("desc1")]
            public string Name { get; set; }
        }
        [Fact]
        public async Task Should_GetMetadataInfo_Description_When_Define_DisplayAttribute_WithDescriptionProperty()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetMetadataInfo_Description_When_Define_DisplayAttribute_WithDescriptionProperty");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.Description.Should().Be("desc1");
        }
        [Metadata("GetMetadataInfo_Description_When_Define_DisplayAttribute_WithDescriptionProperty")]
        internal class User_GetMetadataInfo_Description_When_Define_DisplayAttribute_WithDescriptionProperty
        {
            [Display(Description = "desc1")]
            public string Name { get; set; }
        }

        [Fact]
        public async Task Should_GetMetadataInfo_Description_FromDisplayAttribute_When_Define_DisplayAttribute_And_DescriptionAttribute()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetMetadataInfo_Description_FromDisplayAttribute_When_Define_DisplayAttribute_And_DescriptionAttribute");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.Description.Should().Be("from Display");
        }
        [Metadata("GetMetadataInfo_Description_FromDisplayAttribute_When_Define_DisplayAttribute_And_DescriptionAttribute")]
        internal class User_GetMetadataInfo_Description_FromDisplayAttribute_When_Define_DisplayAttribute_And_DescriptionAttribute
        {
            [Description("from Description")]
            [Display(Description = "from Display")]
            public string Name { get; set; }
        }
        #endregion

        #region NestedClass
        [Fact]
        public async Task Should_GetMetadataInfo_PropertyPath_FromNestedClass()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetMetadataInfo_PropertyPath_ByNestedClass");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.PropertyPath.Should().Be("class.name");
        }
        [Metadata("GetMetadataInfo_PropertyPath_ByNestedClass")]
        class User_GetMetadataInfo_PropertyPath_ByNestedClass
        {
            public NestedClass_GetMetadataInfo_PropertyPath_ByNestedClass Class { get; set; }
        }
        class NestedClass_GetMetadataInfo_PropertyPath_ByNestedClass
        {
            public string Name { get; set; }
        }

        [Fact]
        public async Task Should_GetMetadataInfo_ByNestedClass_WithLoop()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetMetadataInfo_ByNestedClass_WithLoop");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.PropertyPath.Should().Be("name");
        }
        [Metadata("GetMetadataInfo_ByNestedClass_WithLoop")]
        class User_GetMetadataInfo_PropertyPath_ByNestedClass_WithLoop
        {
            public string Name { get; set; }
            public User_GetMetadataInfo_PropertyPath_ByNestedClass_WithLoop Nested { get; set; }
        }

        #endregion

        #region DataSource

        [Fact]
        public async Task Should_GetMetadataInfo_DataSource_From_EditorDataSourceAttribute()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetMetadataInfo_DataSource_From_EditorDataSourceAttribute");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.DataSource.Type.Should().Be(SourceType.DataSource);
            firstColumn.DataSource.Value.Should().Be("abc");
            var config = firstColumn.DataSource.Config.Should().BeOfType<DataSourceConfig>().Subject;
            config.RefName.Should().BeNull();
            config.IsArray.Should().BeFalse();
            config.SingleProperty.Should().BeTrue();
            config.Properties.Should().BeEmpty();
        }
        [Metadata("GetMetadataInfo_DataSource_From_EditorDataSourceAttribute")]
        internal class User_GetMetadataInfo_DataSource_From_EditorDataSourceAttribute
        {
            [EditorDataSource("abc")]
            public string Name { get; set; }
        }
        #endregion

        #region BindToSource
        [Fact]
        public async Task Should_GetMetadataInfo_BindToSource_From_BindToSourceAttribute()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetMetadataInfo_BindToSource_From_BindToSourceAttribute");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.BindTo.Should().NotBeNull();
            firstColumn.BindTo.RefName.Should().Be("userRef");
            firstColumn.BindTo.IsArray.Should().BeTrue();
            firstColumn.BindTo.SingleProperty.Should().BeFalse();
            firstColumn.BindTo.Properties.Should().BeEquivalentTo("Id", "Name");
        }
        [Metadata("GetMetadataInfo_BindToSource_From_BindToSourceAttribute")]
        internal class User_GetMetadataInfo_BindToSource_From_BindToSourceAttribute
        {
            [BindToSource("userRef", isArray: true, singleProperty: false, "Id", "Name")]
            public string Name { get; set; }
        }
        [Fact]
        public async Task Should_GetNullBindToSource_When_NoAttribute()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetMetadataInfo_BindToSource_NoAttribute");
            info.Columns.First().BindTo.Should().BeNull();
        }
        [Metadata("GetMetadataInfo_BindToSource_NoAttribute")]
        internal class User_GetMetadataInfo_BindToSource_NoAttribute
        {
            public string Name { get; set; }
        }
        [Fact]
        public async Task Should_GetBindToSource_And_EnumDataSource_Together()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetBindToSource_And_EnumDataSource_Together");
            var firstColumn = info.Columns.First();
            firstColumn.BindTo.Should().NotBeNull();
            firstColumn.BindTo.RefName.Should().Be("auditRef");
            firstColumn.DataSource.Should().NotBeNull();
            firstColumn.DataSource.Type.Should().Be(SourceType.Enum);
        }
        [Metadata("GetBindToSource_And_EnumDataSource_Together")]
        internal class User_GetBindToSource_And_EnumDataSource_Together
        {
            [BindToSource("auditRef")]
            [EditorEnumSource("abc")]
            public string Name { get; set; }
        }
        #endregion

        #region EnumDataSource
        [Fact]
        public async Task Should_GetMetadataInfo_DataSource_From_EditorEnumSourceAttribute()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetMetadataInfo_DataSource_From_EditorEnumSourceAttribute");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.DataSource.Type.Should().Be(SourceType.Enum);
            firstColumn.DataSource.Value.Should().Be("abc");
            var config = firstColumn.DataSource.Config.Should().BeOfType<EnumSourceConfig>().Subject;
            config.Flag.Should().BeFalse();
            firstColumn.DataSource.Expression.Should().NotBeNull();
        }
        [Metadata("GetMetadataInfo_DataSource_From_EditorEnumSourceAttribute")]
        internal class User_GetMetadataInfo_DataSource_From_EditorEnumSourceAttribute
        {
            [EditorEnumSource("abc")]
            public string Name { get; set; }
        }
        #endregion

        #region ConstDataSource
        [Fact]
        public async Task Should_GetMetadataInfo_DataSource_From_EditorConstantSourceAttribute()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetMetadataInfo_DataSource_From_EditorConstantSourceAttribute");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.DataSource.Should().NotBeNull();
            firstColumn.DataSource.Type.Should().Be(SourceType.Const);
            firstColumn.DataSource.Value.Should().BeEquivalentTo(new object[] { "a", "b" });
        }
        [Metadata("GetMetadataInfo_DataSource_From_EditorConstantSourceAttribute")]
        internal class User_GetMetadataInfo_DataSource_From_EditorConstantSourceAttribute
        {
            [EditorConstantSource("a", "b")]
            public string Name { get; set; }
        }
        #endregion

        #region IgnoreFilterAndIgnoreOrderBy
        [Fact]
        public async Task Should_GetIgnoreFilterAndIgnoreOrderBy_False_When_Property_OnlyHasGetter()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetMetadataInfo_IgnoreFilter_OnlyHasGetter");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.IgnoreFilter.Should().BeFalse();
            firstColumn.IgnoreOrderBy.Should().BeFalse();
        }
        [Metadata("GetMetadataInfo_IgnoreFilter_OnlyHasGetter")]
        internal class User_GetMetadataInfo_IgnoreFilter_OnlyHasGetter
        {
            public string FullName => "abc";
        }

        [Fact]
        public async Task Should_GetIgnoreFilterAndIgnoreOrderBy_Null_When_Property_HasSetter()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetMetadataInfo_IgnoreFilter_HasSetter");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.IgnoreFilter.Should().BeNull();
            firstColumn.IgnoreOrderBy.Should().BeNull();
        }
        [Metadata("GetMetadataInfo_IgnoreFilter_HasSetter")]
        internal class User_GetMetadataInfo_IgnoreFilter_HasSetter
        {
            public string FullName { get; set; }
        }

        [Fact]
        public async Task Should_GetIgnoreFilterAndIgnoreOrderBy_True_When_Define_IgnoreAttributes()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetMetadataInfo_IgnoreFilter_DefineIgnoreAttributes");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.IgnoreFilter.Should().BeTrue();
            firstColumn.IgnoreOrderBy.Should().BeTrue();
        }
        [Metadata("GetMetadataInfo_IgnoreFilter_DefineIgnoreAttributes")]
        internal class User_GetMetadataInfo_IgnoreFilter_DefineIgnoreAttributes
        {
            [IgnoreFilter]
            [IgnoreOrderBy]
            public string FullName { get; set; }
        }

        [Fact]
        public async Task Should_GetIgnoreFilterAndIgnoreOrderBy_True_When_Define_IgnoreAttributes_On_GetterOnlyProperty()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetMetadataInfo_IgnoreFilter_DefineIgnoreAttributesOnGetterOnlyProperty");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.IgnoreFilter.Should().BeTrue();
            firstColumn.IgnoreOrderBy.Should().BeTrue();
        }
        [Metadata("GetMetadataInfo_IgnoreFilter_DefineIgnoreAttributesOnGetterOnlyProperty")]
        internal class User_GetMetadataInfo_IgnoreFilter_DefineIgnoreAttributesOnGetterOnlyProperty
        {
            [IgnoreFilter]
            [IgnoreOrderBy]
            public string FullName => "abc";
        }
        #endregion

        #region DateTimeType
        [Fact]
        public async Task Should_GetDateTimeType_Meta()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetDateTimeType_Meta");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.IsArray.Should().BeFalse();
            firstColumn.DataTypeName.Should().Be("datetime");
        }
        [Metadata("GetDateTimeType_Meta")]
        internal class GetDateTimeType_Meta
        {
            public DateTime Name { get; set; }
        }
        [Fact]
        public async Task Should_GetNullableDateTimeType_Meta()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetNullableDateTimeType_Meta");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.IsArray.Should().BeFalse();
            firstColumn.DataTypeName.Should().Be("datetime");
        }
        [Metadata("GetNullableDateTimeType_Meta")]
        internal class GetNullableDateTimeType_Meta
        {
            public DateTime? Name { get; set; }
        }
        [Fact]
        public async Task Should_GetGuidType_Meta()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetGuidType_Meta");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.IsArray.Should().BeFalse();
            firstColumn.DataTypeName.Should().Be("guid");
        }
        [Metadata("GetGuidType_Meta")]
        internal class GetGuidType_Meta
        {
            public Guid Name { get; set; }
        }
        [Fact]
        public async Task Should_GetNullableGuidType_Meta()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetNullableGuidType_Meta");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.IsArray.Should().BeFalse();
            firstColumn.DataTypeName.Should().Be("guid");
        }
        [Metadata("GetNullableGuidType_Meta")]
        internal class GetNullableGuidType_Meta
        {
            public Guid? Name { get; set; }
        }
        #endregion

        #region Required
        [Fact]
        public async Task Should_GetMetadataInfo_Required_False_When_No_RequiredAttribute()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetMetadataInfo_Required_NoAttribute");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.Required.Should().BeFalse();
        }
        [Metadata("GetMetadataInfo_Required_NoAttribute")]
        internal class User_GetMetadataInfo_Required_NoAttribute
        {
            public string Name { get; set; }
        }

        [Fact]
        public async Task Should_GetMetadataInfo_Required_True_When_Define_RequiredAttribute()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetMetadataInfo_Required_WithAttribute");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.Required.Should().BeTrue();
        }
        [Metadata("GetMetadataInfo_Required_WithAttribute")]
        internal class User_GetMetadataInfo_Required_WithAttribute
        {
            [Required]
            public string Name { get; set; }
        }
        #endregion

        #region DictionaryType
        [Fact]
        public async Task Should_GetDictionaryType_Meta()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetDictionaryType_Meta");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.IsArray.Should().BeFalse();
            firstColumn.DataTypeName.Should().Be("object");
        }
        [Metadata("GetDictionaryType_Meta")]
        internal class GetDictionaryType_Meta
        {
            public Dictionary<string, string> Name { get; set; }
        }
        [Fact]
        public async Task Should_GetReadOnlyDictionaryType_Meta()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetReadOnlyDictionaryType_Meta");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.IsArray.Should().BeFalse();
            firstColumn.DataTypeName.Should().Be("object");
        }
        [Metadata("GetReadOnlyDictionaryType_Meta")]
        internal class GetReadOnlyDictionaryType_Meta
        {
            public IReadOnlyDictionary<string, string> Name { get; set; }
        }
        [Fact]
        public async Task Should_GetDictionaryWithEnumValue_Meta()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetDictionaryWithEnumValue_Meta");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.IsArray.Should().BeFalse();
            firstColumn.DataTypeName.Should().Be("object");
        }
        [Metadata("GetDictionaryWithEnumValue_Meta")]
        internal class GetDictionaryWithEnumValue_Meta
        {
            public Dictionary<string, AuditLevel> SupportAuditflows { get; set; }
        }
        #endregion

        #region DataKind
        [Fact]
        public async Task Should_GetDataKind_From_DataTypeAttribute()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetDataKind_From_DataTypeAttribute");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.DataKind.Should().Be("emailaddress");
        }
        [Metadata("GetDataKind_From_DataTypeAttribute")]
        internal class User_GetDataKind_From_DataTypeAttribute
        {
            [DataType(DataType.EmailAddress)]
            public string Email { get; set; }
        }
        [Fact]
        public async Task Should_GetDataKind_Null_When_NoDataTypeAttribute()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetDataKind_Null_When_NoDataTypeAttribute");
            info.Columns.First().DataKind.Should().BeNull();
        }
        [Metadata("GetDataKind_Null_When_NoDataTypeAttribute")]
        internal class User_GetDataKind_Null_When_NoDataTypeAttribute
        {
            public string Name { get; set; }
        }
        #endregion

        #region Unit
        [Fact]
        public async Task Should_GetUnit_From_UnitAttribute()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetUnit_From_UnitAttribute");
            info.Columns.Count.Should().Be(1);
            var firstColumn = info.Columns.First();
            firstColumn.Unit.Should().Be("kg");
            firstColumn.Tags.Should().ContainKey(UnitAttribute.TagKey);
            firstColumn.Tags[UnitAttribute.TagKey].Should().Be("kg");
        }
        [Metadata("GetUnit_From_UnitAttribute")]
        internal class User_GetUnit_From_UnitAttribute
        {
            [Unit("kg")]
            public decimal Weight { get; set; }
        }
        [Fact]
        public async Task Should_GetUnit_Null_When_NoUnitAttribute()
        {
            var service = this.GetService<IMetadataService>();
            var info = await service.GetMetadataInfo("GetUnit_Null_When_NoUnitAttribute");
            info.Columns.First().Unit.Should().BeNull();
        }
        [Metadata("GetUnit_Null_When_NoUnitAttribute")]
        internal class User_GetUnit_Null_When_NoUnitAttribute
        {
            public string Name { get; set; }
        }
        #endregion

    }
    public enum AuditLevel
    {
        [Display(Name = "区县审核", Order = 0)]
        Manual = 0,
        [Display(Name = "学校审核", Order = 1)]
        Self = 1,
        [Display(Name = "自动通过", Order = 2)]
        AutoPass = 9,
    }

    // 模拟 YS.Knife.Query 中的同名特性，用于验证按特性名称识别的逻辑（测试项目不引用该类库）
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class IgnoreFilterAttribute : Attribute
    {
    }

    [AttributeUsage(AttributeTargets.Property)]
    public sealed class IgnoreOrderByAttribute : Attribute
    {
    }
}
