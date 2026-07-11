using Microsoft.AspNetCore.Mvc.Rendering;
using MiniBookstoreCatalogMVC.Repositories;

namespace MiniBookstoreCatalogMVC.Services
{
    public class PublisherService : IPublisherService
    {
        private readonly IPublisherRepository _publisherRepository;

        public PublisherService(IPublisherRepository publisherRepository)
        {
            _publisherRepository = publisherRepository;
        }

        public async Task<List<SelectListItem>> GetPublisherOptionsAsync()
        {
            var publishers = await _publisherRepository.GetAllAsync();
            return publishers.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = p.Name
            }).ToList();
        }
    }
}
