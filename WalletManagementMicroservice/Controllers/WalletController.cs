using DataAccess.Repositories;
using Microsoft.AspNetCore.Mvc;
using WalletManagementMicroservice.Singleton;
using wmm.Models;
using wmm.Models.DTO;

namespace WalletManagementMicroservice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WalletController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<WalletController> _logger;

        public WalletController(IUnitOfWork unitOfWork, ILogger<WalletController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateWallet(CreateWalletRequestDTO request)
        {
            var wallet = new Wallet
            {
                UserId = request.UserId,
                Type = request.Type
            };

            await _unitOfWork.Wallets.AddAsync(wallet);
            await _unitOfWork.CommitAsync();

            return CreatedAtAction(nameof(GetWallet), new { walletId = wallet.WalletId }, wallet);
        }

        [HttpGet("{walletId}")]
        public async Task<IActionResult> GetWallet(Guid walletId)
        {
            // time endpoint 
            var start = DateTime.UtcNow;
            var wallet = await _unitOfWork.Wallets.GetByIdAsync(walletId);
            var end = DateTime.UtcNow;
            _logger.LogInformation($"GetWallet took {end - start} ms for walletId: {walletId}");
            Console.WriteLine($"GetWallet took {end - start} ms for walletId: {walletId}");
            return wallet == null ? NotFound() : Ok(wallet);
        }

        [HttpGet]
        public async Task<IActionResult> GetWalletsByUser([FromQuery] Guid userId)
        {
            var start = DateTime.UtcNow;
            var wallets = await _unitOfWork.Wallets.GetByOwnerAsync(userId);
            var end = DateTime.UtcNow;
            _logger.LogInformation($"GetWalletsByUser took {end - start} ms for userId: {userId}");
            Console.WriteLine($"GetWalletsByUser took {end - start} ms for userId: {userId}");
            return Ok(wallets);
        }

        [HttpPost("{walletId}/generate-address")]
        public async Task<IActionResult> GenerateAddress(Guid walletId, GenerateAddressRequestDTO request)
        {
            var start = DateTime.UtcNow;
            var wallet = await _unitOfWork.Wallets.FirstOrDefaultAsync(w => w.WalletId == walletId);
            if (wallet == null) return NotFound();
            if (wallet.Status != WalletStatus.ACTIVE) return BadRequest("Wallet is not active.");

            string generatedAddress = "";

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(StaticData.keyValuePairs["SoftHSM_API_URI"]);

                    if(request.Network.ToLower() == "bitcoin" || request.Network.ToLower() == "btc")
                    {
                        int type = 0;
                        switch (request.Type?.ToLower())
                        {
                            case "legacy":
                                type = 0; // Legacy address
                                break;
                            case "segwit":
                                type = 1; // SegWit address
                                break;
                            case "taprootbip86":
                                type = 3; // TaprootBIP86 address
                                break;
                            default:
                                type = 0; // Default to legacy if not specified
                                break;
                        }   
                        var response = await client.GetStringAsync($"api/softhsm/bitcoin/{request.NetworkName}/address/{type}/{request.DerivationPath}"); 

                        if (!string.IsNullOrEmpty(response))
                        {
                            generatedAddress = response.Trim('"'); // Remove quotes if present
                        }
                    }
                    else if(request.Network.ToLower() == "ethereum" || request.Network.ToLower() == "eth")
                    {
                        var response = await client.GetStringAsync($"api/softhsm/ethereum/address/{request.DerivationPath}");

                        if (!string.IsNullOrEmpty(response))
                        {
                            generatedAddress = response.Trim('"'); // Remove quotes if present
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking wallet status");
                return StatusCode(500, "Internal server error");
            }

            if (generatedAddress == null || generatedAddress == "")
            {
                return StatusCode(500, "Internal server error");
            }

            var address = new Address
            {
                WalletId = walletId,
                Network = request.Network,
                WalletAddress = generatedAddress,
                DerivationPath = request.DerivationPath,
                Tag = request.Tag
            };

            await _unitOfWork.Addresses.AddAsync(address);
            await _unitOfWork.CommitAsync();
            var end = DateTime.UtcNow;
            _logger.LogInformation($"GenerateAddress took {end - start} ms for walletId: {walletId}");
            Console.WriteLine($"GenerateAddress took {end - start} ms for walletId: {walletId}");
            return Ok(address.Id);
        }

        [HttpPatch("{walletId}/status")]
        public async Task<IActionResult> UpdateStatus(Guid walletId, [FromQuery] WalletStatus status)
        {
            var start = DateTime.UtcNow;
            var wallet = await _unitOfWork.Wallets.GetByIdAsync(walletId);
            if (wallet == null) return NotFound();

            wallet.Status = status;
            await _unitOfWork.Wallets.UpdateAsync(wallet);
            await _unitOfWork.CommitAsync();
            var end = DateTime.UtcNow;
            _logger.LogInformation($"UpdateStatus took {end - start} ms for walletId: {walletId}");
            Console.WriteLine($"UpdateStatus took {end - start} ms for walletId: {walletId}");
            return NoContent();
        }

        [HttpGet("{walletId}/addresses")]
        public async Task<IActionResult> GetAddresses(Guid walletId)
        {
            var start = DateTime.UtcNow;
            var addresses = await _unitOfWork.Addresses.GetAsync(a => a.WalletId == walletId);
            var end = DateTime.UtcNow;
            _logger.LogInformation($"GetAddresses took {end - start} ms for walletId: {walletId}");
            Console.WriteLine($"GetAddresses took {end - start} ms for walletId: {walletId}");
            return Ok(addresses);
        }

        [HttpPost("validate-address")]
        public IActionResult ValidateAddress([FromQuery] string address)
        {
            var start = DateTime.UtcNow;
            bool isValid = true;
            var end = DateTime.UtcNow;
            _logger.LogInformation($"ValidateAddress took {end - start} ms for address: {address}");
            Console.WriteLine($"ValidateAddress took {end - start} ms for address: {address}");
            return Ok(new { Address = address, IsValid = isValid });

        }

    }
}