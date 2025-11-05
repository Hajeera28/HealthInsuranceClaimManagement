using HealthInsuranceAPI.Interface;
using HealthInsuranceAPI.Models;
using HealthInsuranceAPI.Services;
using Moq;

namespace health.Tests;

[TestFixture]
public class HospitalServiceTests
{
    private Mock<IHospital> _mockRepository;
    private HospitalService _hospitalService;
    private Hospital _testHospital;

    [SetUp]
    public void Setup()
    {
        _mockRepository = new Mock<IHospital>();
        _hospitalService = new HospitalService(_mockRepository.Object);
        _testHospital = new Hospital
        {
            HospitalId = 1,
            HospitalName = "Test Hospital",
            Address = "123 Test Street",
            ContactNumber = "1234567890",
            IsDeleted = false
        };
    }

    [Test]
    public async Task GetAllHospitalsAsync_ReturnsAllHospitals()
    {
       
        var hospitals = new List<Hospital> { _testHospital };
        _mockRepository.Setup(r => r.GetAllHospitals()).ReturnsAsync(hospitals);

        
        var result = await _hospitalService.GetAllHospitalsAsync();

       
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count(), Is.EqualTo(1));
        Assert.That(result.First().HospitalName, Is.EqualTo("Test Hospital"));
        _mockRepository.Verify(r => r.GetAllHospitals(), Times.Once);
    }

    [Test]
    public async Task GetHospitalByIdAsync_ValidId_ReturnsHospital()
    {
       
        _mockRepository.Setup(r => r.GetHospitalById(1)).ReturnsAsync(_testHospital);

        
        var result = await _hospitalService.GetHospitalByIdAsync(1);

       
        Assert.That(result, Is.Not.Null);
        Assert.That(result.HospitalId, Is.EqualTo(1));
        Assert.That(result.HospitalName, Is.EqualTo("Test Hospital"));
        _mockRepository.Verify(r => r.GetHospitalById(1), Times.Once);
    }

    [Test]
    public async Task AddHospitalAsync_ValidHospital_ReturnsAddedHospital()
    {
       
        _mockRepository.Setup(r => r.AddHospital(_testHospital)).ReturnsAsync(_testHospital);

       
        var result = await _hospitalService.AddHospitalAsync(_testHospital);

        
        Assert.That(result, Is.Not.Null);
        Assert.That(result.HospitalName, Is.EqualTo("Test Hospital"));
        _mockRepository.Verify(r => r.AddHospital(_testHospital), Times.Once);
    }

    [Test]
    public async Task UpdateHospitalAsync_ValidHospital_ReturnsUpdatedHospital()
    {
        
        var updatedHospital = new Hospital
        {
            HospitalId = 1,
            HospitalName = "Updated Hospital",
            Address = "456 Updated Street",
            ContactNumber = "0987654321"
        };
        _mockRepository.Setup(r => r.UpdateHospital(1, updatedHospital)).ReturnsAsync(updatedHospital);

        
        var result = await _hospitalService.UpdateHospitalAsync(1, updatedHospital);

       
        Assert.That(result, Is.Not.Null);
        Assert.That(result.HospitalName, Is.EqualTo("Updated Hospital"));
        _mockRepository.Verify(r => r.UpdateHospital(1, updatedHospital), Times.Once);
    }

    [Test]
    public async Task DeleteHospitalAsync_ValidId_ReturnsDeletedHospital()
    {
        
        var deletedHospital = new Hospital { HospitalId = 1, IsDeleted = true };
        _mockRepository.Setup(r => r.DeleteHospital(1)).ReturnsAsync(deletedHospital);

        
        var result = await _hospitalService.DeleteHospitalAsync(1);

        
        Assert.That(result, Is.Not.Null);
        Assert.That(result.HospitalId, Is.EqualTo(1));
        _mockRepository.Verify(r => r.DeleteHospital(1), Times.Once);
    }

    [Test]
    public void GetHospitalByIdAsync_InvalidId_ThrowsException()
    {
       
        _mockRepository.Setup(r => r.GetHospitalById(999))
            .ThrowsAsync(new KeyNotFoundException("Hospital not found"));

        
        var ex = Assert.ThrowsAsync<KeyNotFoundException>(
            async () => await _hospitalService.GetHospitalByIdAsync(999));
        Assert.That(ex.Message, Is.EqualTo("Hospital not found"));
        _mockRepository.Verify(r => r.GetHospitalById(999), Times.Once);
    }

    [Test]
    public void AddHospitalAsync_NullHospital_ThrowsException()
    {
        
        _mockRepository.Setup(r => r.AddHospital(null))
            .ThrowsAsync(new ArgumentNullException("hospital"));

        
        Assert.ThrowsAsync<ArgumentNullException>(
            async () => await _hospitalService.AddHospitalAsync(null));
        _mockRepository.Verify(r => r.AddHospital(null), Times.Once);
    }

    [Test]
    public void UpdateHospitalAsync_InvalidId_ThrowsException()
    {
        
        _mockRepository.Setup(r => r.UpdateHospital(999, _testHospital))
            .ThrowsAsync(new KeyNotFoundException("Hospital not found"));

        
        var ex = Assert.ThrowsAsync<KeyNotFoundException>(
            async () => await _hospitalService.UpdateHospitalAsync(999, _testHospital));
        Assert.That(ex.Message, Is.EqualTo("Hospital not found"));
        _mockRepository.Verify(r => r.UpdateHospital(999, _testHospital), Times.Once);
    }

    [Test]
    public void DeleteHospitalAsync_InvalidId_ThrowsException()
    {
        _mockRepository.Setup(r => r.DeleteHospital(999))
            .ThrowsAsync(new KeyNotFoundException("Hospital not found"));

        
        var ex = Assert.ThrowsAsync<KeyNotFoundException>(
            async () => await _hospitalService.DeleteHospitalAsync(999));
        Assert.That(ex.Message, Is.EqualTo("Hospital not found"));
        _mockRepository.Verify(r => r.DeleteHospital(999), Times.Once);
    }
}
