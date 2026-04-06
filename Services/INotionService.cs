using MySimpleBackend.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MySimpleBackend.Services;

public interface INotionService
{
    Task<List<NotionTask>> ReadDbAsync();
    //Task<bool> UpdateDbAsync(List<NotionTask> tasks);
}