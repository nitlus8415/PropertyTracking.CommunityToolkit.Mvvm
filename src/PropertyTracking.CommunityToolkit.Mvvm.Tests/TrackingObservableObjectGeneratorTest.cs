using System.Linq;

namespace PropertyTracking.CommunityToolkit.Mvvm.Tests;

public class TrackingObservableObjectGeneratorTest
{
	[Fact]
	public void BindNameTest()
	{
		var data = new TestData();
		var model = new ObservableModel();
		InitModel(model, data);

		Assert.Equal(ModelNameStr, model.NameDepended);
	}

	[Fact]
	public void BindNestedTest()
	{
		var data = new TestData();
		var model = new ObservableModel();
		InitModel(model, data);

		Assert.Equal(NestedNameStr, model.NestedNameDepended);
	}

	[Fact]
	public void BindCountTest()
	{
		var data = new TestData();
		var model = new ObservableModel();
		InitModel(model, data);

		Assert.Equal(1, model.CountDepended);
	}

	[Fact]
	public void CalculatedTest()
	{
		var data = new TestData();
		var model = new ObservableModel();
		InitModel(model, data);

		Assert.Equal(2, data.ChCalculatedCnt);
	}

	[Fact]
	public void SubscribeTest()
	{
		var data = new TestData();
		var model = new ObservableModel();
		InitModel(model, data);

		Assert.Equal(1, data.ChSubscribeCnt);
	}

	[Fact]
	public void AllTest()
	{
		var data = new TestData();
		var model = new ObservableModel();
		InitModel(model, data);


		Assert.Equal(ModelNameStr, model.NameDepended);
		Assert.Equal(NestedNameStr, model.NestedNameDepended);
		Assert.Equal(1, model.CountDepended);
		Assert.Equal(1, model.NestedCountDepended);

		Assert.Equal(2, data.ChCalculatedCnt);
		Assert.Equal(1, data.ChSubscribeCnt);
		Assert.Equal(1, data.NestedChSubscribeCnt);

		Assert.Equal($"{ModelItemStr}/1", data.ChCalculated);
		Assert.Equal($"{ModelItemStr}/1", data.ChSubscribe);
		Assert.Equal($"{NestedItemStr}/1", data.NestedChSubscribe);

		data.ResetCnts();

		model.Items.Add(ModelItemAddedStr);
		model.Nested.Items.Add(NestedItemAddedStr);

		Assert.Equal(2, data.ChCalculatedCnt);
		Assert.Equal(1, data.ChSubscribeCnt);
		Assert.Equal(1, data.NestedChSubscribeCnt);

		Assert.Equal($"{ModelItemStr}/2", data.ChCalculated);
		Assert.Equal($"{ModelItemStr}/2", data.ChSubscribe);
		Assert.Equal($"{NestedItemStr}/2", data.NestedChSubscribe);
	}


	protected const string ModelNameStr = "a";

	protected const string NestedNameStr = "Na";

	protected const string ModelItemStr = "ia";

	protected const string NestedItemStr = "Nia";

	protected const string ModelItemAddedStr = "iB";

	protected const string NestedItemAddedStr = "NiB";


	protected void InitModel(ObservableModel model, TestData data)
	{
		model.PropertyChanged +=
			(s, e) =>
			{
				if (s == model && e.PropertyName == nameof(model.FirstDepended))
				{
					data.ChCalculatedCnt++;
					data.ChCalculated = model.FirstDepended;
				}
			};
		model.ItemsChanged =
			() =>
			{
				data.ChSubscribeCnt++;
				data.ChSubscribe = $"{model.Items?.FirstOrDefault()}/{model.Items?.Count ?? 0}";
			};
		model.NestedItemsChanged =
			() =>
			{
				data.NestedChSubscribeCnt++;
				data.NestedChSubscribe = $"{model.Nested.Items?.FirstOrDefault()}/{model.Nested.Items?.Count ?? 0}";
			};

		model.Name = ModelNameStr;
		model.Nested.Name = NestedNameStr;
		model.Items.Add(ModelItemStr);
		model.Nested.Items.Add(NestedItemStr);
	}


	protected class TestData
	{
		public TestData()
		{
			ResetCnts();
		}

		public void ResetCnts()
		{
			ChCalculatedCnt = 0;
			ChSubscribeCnt = 0;
			NestedChSubscribeCnt = 0;
		}

		public int ChCalculatedCnt;
		public int ChSubscribeCnt;
		public int NestedChSubscribeCnt;

		public string? ChCalculated = null;
		public string? ChSubscribe = null;
		public string? NestedChSubscribe = null;
	}
}
