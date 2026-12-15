using AlincaSoftApi.Abstractions.InternalService;
using AlincaSoftApi.Authorization;
using AlincaSoftApi.DTOs.BlogDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlincaSoftApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Policy = Policies.Staff)]
public class AdminController(
    IAboutService aboutService,
    ICategoryService categoryService,
    IProjectService projectService,
    IServiceService serviceService,
    IProductService productService,
    IStatService statService,
    IPartnerService partnerService,
    IContentBlockService contentBlockService,
    ITechGroupService techGroupService,
    IContactInfoService contactInfoService,
    IContactUsService contactUsService,
    IBlogService blogService,
    ISeoService seoService,
    IUserService userService) : ControllerBase
{
    #region About
    [HttpGet("abouts")]
    [Authorize(Policy = Permissions.Content)]
    public async Task<IActionResult> GetAllAbouts(CancellationToken cancellationToken = default)
    {
        var response = await aboutService.GetAllAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("abouts/{id:guid}")]
    [Authorize(Policy = Permissions.Content)]
    public async Task<IActionResult> GetAboutById(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await aboutService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpPost("abouts")]
    [Authorize(Policy = Permissions.Content)]
    public async Task<IActionResult> CreateAbout([FromForm] AboutPostDTO postDTO, CancellationToken cancellationToken = default)
    {
        var response = await aboutService.CreateAsync(postDTO, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [HttpPut("abouts/{id:guid}")]
    [Authorize(Policy = Permissions.Content)]
    public async Task<IActionResult> UpdateAbout(Guid id, [FromForm] AboutPutDTO putDTO, CancellationToken cancellationToken = default)
    {
        var response = await aboutService.UpdateAsync(id, putDTO, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("abouts/{id:guid}")]
    [Authorize(Policy = Permissions.Content)]
    public async Task<IActionResult> DeleteAbout(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await aboutService.DeleteAsync(id, cancellationToken);
        return Ok(response);
    }
    #endregion

    #region Category
    [HttpGet("categories")]
    [Authorize(Policy = Permissions.Projects)]
    public async Task<IActionResult> GetAllCategories(CancellationToken cancellationToken = default)
    {
        var response = await categoryService.GetAllAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("categories/{id:guid}")]
    [Authorize(Policy = Permissions.Projects)]
    public async Task<IActionResult> GetCategoryById(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await categoryService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpPost("categories")]
    [Authorize(Policy = Permissions.Projects)]
    public async Task<IActionResult> CreateCategory([FromBody] CategoryPostDTO postDTO, CancellationToken cancellationToken = default)
    {
        var response = await categoryService.CreateAsync(postDTO, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [HttpPut("categories/{id:guid}")]
    [Authorize(Policy = Permissions.Projects)]
    public async Task<IActionResult> UpdateCategory(Guid id, [FromBody] CategoryPutDTO putDTO, CancellationToken cancellationToken = default)
    {
        var response = await categoryService.UpdateAsync(id, putDTO, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("categories/{id:guid}")]
    [Authorize(Policy = Permissions.Projects)]
    public async Task<IActionResult> DeleteCategory(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await categoryService.DeleteAsync(id, cancellationToken);
        return Ok(response);
    }
    #endregion

    #region Project
    [HttpGet("projects")]
    [Authorize(Policy = Permissions.Projects)]
    public async Task<IActionResult> GetAllProjects(CancellationToken cancellationToken = default)
    {
        var response = await projectService.GetAllAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("projects/{id:guid}")]
    [Authorize(Policy = Permissions.Projects)]
    public async Task<IActionResult> GetProjectById(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await projectService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpPost("projects")]
    [Authorize(Policy = Permissions.Projects)]
    [RequestSizeLimit(25 * 1024 * 1024)] // main image + up to 10 gallery images of 2MB each
    public async Task<IActionResult> CreateProject([FromForm] ProjectPostDTO postDTO, CancellationToken cancellationToken = default)
    {
        var response = await projectService.CreateAsync(postDTO, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [HttpPut("projects/{id:guid}")]
    [Authorize(Policy = Permissions.Projects)]
    [RequestSizeLimit(25 * 1024 * 1024)] // main image + up to 10 gallery images of 2MB each
    public async Task<IActionResult> UpdateProject(Guid id, [FromForm] ProjectPutDTO putDTO, CancellationToken cancellationToken = default)
    {
        var response = await projectService.UpdateAsync(id, putDTO, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("projects/{id:guid}")]
    [Authorize(Policy = Permissions.Projects)]
    public async Task<IActionResult> DeleteProject(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await projectService.DeleteAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("projects/images/{imageId:guid}")]
    [Authorize(Policy = Permissions.Projects)]
    public async Task<IActionResult> DeleteProjectImage(Guid imageId, CancellationToken cancellationToken = default)
    {
        var response = await projectService.DeleteImageAsync(imageId, cancellationToken);
        return Ok(response);
    }
    #endregion

    #region Service
    [HttpGet("services")]
    [Authorize(Policy = Permissions.Services)]
    public async Task<IActionResult> GetAllServices(CancellationToken cancellationToken = default)
    {
        var response = await serviceService.GetAllAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("services/{id:guid}")]
    [Authorize(Policy = Permissions.Services)]
    public async Task<IActionResult> GetServiceById(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await serviceService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpPost("services")]
    [Authorize(Policy = Permissions.Services)]
    public async Task<IActionResult> CreateService([FromBody] ServicePostDTO postDTO, CancellationToken cancellationToken = default)
    {
        var response = await serviceService.CreateAsync(postDTO, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [HttpPut("services/{id:guid}")]
    [Authorize(Policy = Permissions.Services)]
    public async Task<IActionResult> UpdateService(Guid id, [FromBody] ServicePutDTO putDTO, CancellationToken cancellationToken = default)
    {
        var response = await serviceService.UpdateAsync(id, putDTO, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("services/{id:guid}")]
    [Authorize(Policy = Permissions.Services)]
    public async Task<IActionResult> DeleteService(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await serviceService.DeleteAsync(id, cancellationToken);
        return Ok(response);
    }
    #endregion

    #region Product
    [HttpGet("products")]
    [Authorize(Policy = Permissions.Services)]
    public async Task<IActionResult> GetAllProducts(CancellationToken cancellationToken = default)
    {
        var response = await productService.GetAllAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("products/{id:guid}")]
    [Authorize(Policy = Permissions.Services)]
    public async Task<IActionResult> GetProductById(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await productService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpPost("products")]
    [Authorize(Policy = Permissions.Services)]
    public async Task<IActionResult> CreateProduct([FromBody] ProductPostDTO postDTO, CancellationToken cancellationToken = default)
    {
        var response = await productService.CreateAsync(postDTO, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [HttpPut("products/{id:guid}")]
    [Authorize(Policy = Permissions.Services)]
    public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] ProductPutDTO putDTO, CancellationToken cancellationToken = default)
    {
        var response = await productService.UpdateAsync(id, putDTO, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("products/{id:guid}")]
    [Authorize(Policy = Permissions.Services)]
    public async Task<IActionResult> DeleteProduct(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await productService.DeleteAsync(id, cancellationToken);
        return Ok(response);
    }
    #endregion

    #region Stat
    [HttpGet("stats")]
    [Authorize(Policy = Permissions.Content)]
    public async Task<IActionResult> GetAllStats(CancellationToken cancellationToken = default)
    {
        var response = await statService.GetAllAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("stats/{id:guid}")]
    [Authorize(Policy = Permissions.Content)]
    public async Task<IActionResult> GetStatById(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await statService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpPost("stats")]
    [Authorize(Policy = Permissions.Content)]
    public async Task<IActionResult> CreateStat([FromBody] StatPostDTO postDTO, CancellationToken cancellationToken = default)
    {
        var response = await statService.CreateAsync(postDTO, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [HttpPut("stats/{id:guid}")]
    [Authorize(Policy = Permissions.Content)]
    public async Task<IActionResult> UpdateStat(Guid id, [FromBody] StatPutDTO putDTO, CancellationToken cancellationToken = default)
    {
        var response = await statService.UpdateAsync(id, putDTO, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("stats/{id:guid}")]
    [Authorize(Policy = Permissions.Content)]
    public async Task<IActionResult> DeleteStat(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await statService.DeleteAsync(id, cancellationToken);
        return Ok(response);
    }
    #endregion

    #region Partner
    [HttpGet("partners")]
    [Authorize(Policy = Permissions.Partners)]
    public async Task<IActionResult> GetAllPartners(CancellationToken cancellationToken = default)
    {
        var response = await partnerService.GetAllAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("partners/{id:guid}")]
    [Authorize(Policy = Permissions.Partners)]
    public async Task<IActionResult> GetPartnerById(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await partnerService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpPost("partners")]
    [Authorize(Policy = Permissions.Partners)]
    [RequestSizeLimit(5 * 1024 * 1024)] // one logo of up to 2MB
    public async Task<IActionResult> CreatePartner([FromForm] PartnerPostDTO postDTO, CancellationToken cancellationToken = default)
    {
        var response = await partnerService.CreateAsync(postDTO, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [HttpPut("partners/{id:guid}")]
    [Authorize(Policy = Permissions.Partners)]
    [RequestSizeLimit(5 * 1024 * 1024)] // one logo of up to 2MB
    public async Task<IActionResult> UpdatePartner(Guid id, [FromForm] PartnerPutDTO putDTO, CancellationToken cancellationToken = default)
    {
        var response = await partnerService.UpdateAsync(id, putDTO, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("partners/{id:guid}")]
    [Authorize(Policy = Permissions.Partners)]
    public async Task<IActionResult> DeletePartner(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await partnerService.DeleteAsync(id, cancellationToken);
        return Ok(response);
    }
    #endregion

    #region ContentBlock
    [HttpGet("content-blocks")]
    [Authorize(Policy = Permissions.Content)]
    public async Task<IActionResult> GetAllContentBlocks(CancellationToken cancellationToken = default)
    {
        var response = await contentBlockService.GetAllAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("content-blocks/{id:guid}")]
    [Authorize(Policy = Permissions.Content)]
    public async Task<IActionResult> GetContentBlockById(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await contentBlockService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpPost("content-blocks")]
    [Authorize(Policy = Permissions.Content)]
    public async Task<IActionResult> CreateContentBlock([FromBody] ContentBlockPostDTO postDTO, CancellationToken cancellationToken = default)
    {
        var response = await contentBlockService.CreateAsync(postDTO, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [HttpPut("content-blocks/{id:guid}")]
    [Authorize(Policy = Permissions.Content)]
    public async Task<IActionResult> UpdateContentBlock(Guid id, [FromBody] ContentBlockPutDTO putDTO, CancellationToken cancellationToken = default)
    {
        var response = await contentBlockService.UpdateAsync(id, putDTO, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("content-blocks/{id:guid}")]
    [Authorize(Policy = Permissions.Content)]
    public async Task<IActionResult> DeleteContentBlock(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await contentBlockService.DeleteAsync(id, cancellationToken);
        return Ok(response);
    }
    #endregion

    #region TechGroup
    [HttpGet("tech-groups")]
    [Authorize(Policy = Permissions.Technologies)]
    public async Task<IActionResult> GetAllTechGroups(CancellationToken cancellationToken = default)
    {
        var response = await techGroupService.GetAllAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("tech-groups/{id:guid}")]
    [Authorize(Policy = Permissions.Technologies)]
    public async Task<IActionResult> GetTechGroupById(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await techGroupService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpPost("tech-groups")]
    [Authorize(Policy = Permissions.Technologies)]
    public async Task<IActionResult> CreateTechGroup([FromBody] TechGroupPostDTO postDTO, CancellationToken cancellationToken = default)
    {
        var response = await techGroupService.CreateAsync(postDTO, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [HttpPut("tech-groups/{id:guid}")]
    [Authorize(Policy = Permissions.Technologies)]
    public async Task<IActionResult> UpdateTechGroup(Guid id, [FromBody] TechGroupPutDTO putDTO, CancellationToken cancellationToken = default)
    {
        var response = await techGroupService.UpdateAsync(id, putDTO, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("tech-groups/{id:guid}")]
    [Authorize(Policy = Permissions.Technologies)]
    public async Task<IActionResult> DeleteTechGroup(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await techGroupService.DeleteAsync(id, cancellationToken);
        return Ok(response);
    }
    #endregion

    #region ContactInfo
    [HttpGet("contact-info")]
    [Authorize(Policy = Permissions.Content)]
    public async Task<IActionResult> GetContactInfo(CancellationToken cancellationToken = default)
    {
        var response = await contactInfoService.GetContactInfoAsync(cancellationToken);
        return Ok(response);
    }

    [HttpPut("contact-info")]
    [Authorize(Policy = Permissions.Content)]
    public async Task<IActionResult> UpdateContactInfo([FromBody] ContactInfoPutDTO putDTO, CancellationToken cancellationToken = default)
    {
        var response = await contactInfoService.UpdateContactInfoAsync(putDTO, cancellationToken);
        return Ok(response);
    }
    #endregion

    #region Message
    [HttpGet("messages")]
    [Authorize(Policy = Permissions.Messages)]
    public async Task<IActionResult> GetAllMessages(
        [FromQuery] MessageType? type, [FromQuery] MessageStatus? status,
        int page = 1, int size = 20, CancellationToken cancellationToken = default)
    {
        var response = await contactUsService.GetAllAsync(type, status, page, size, cancellationToken);
        return Ok(response);
    }

    [HttpGet("messages/{id:guid}")]
    [Authorize(Policy = Permissions.Messages)]
    public async Task<IActionResult> GetMessageById(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await contactUsService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpPatch("messages/{id:guid}/status")]
    [Authorize(Policy = Permissions.Messages)]
    public async Task<IActionResult> ChangeMessageStatus(
        Guid id, [FromBody] MessageStatusPutDTO putDTO, CancellationToken cancellationToken = default)
    {
        var response = await contactUsService.ChangeStatusAsync(id, putDTO.Status, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("messages/{id:guid}")]
    [Authorize(Policy = Permissions.Messages)]
    public async Task<IActionResult> DeleteMessage(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await contactUsService.DeleteAsync(id, cancellationToken);
        return Ok(response);
    }
    #endregion

    #region User
    [HttpGet("permissions")]
    [Authorize(Policy = Policies.AdminOnly)]
    public IActionResult GetPermissions()
    {
        var response = userService.GetPermissions();
        return Ok(response);
    }

    [HttpPut("users/{id:guid}/permissions")]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<IActionResult> UpdateUserPermissions(Guid id, [FromBody] UserPermissionsPutDTO putDTO)
    {
        var response = await userService.UpdatePermissionsAsync(id, putDTO);
        return Ok(response);
    }

    [HttpGet("users")]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<IActionResult> GetAllUsers(CancellationToken cancellationToken = default)
    {
        var response = await userService.GetAllAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("users/{id:guid}")]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<IActionResult> GetUserById(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await userService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpPut("users/{id:guid}")]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UserPutDTO putDTO)
    {
        var response = await userService.UpdateAsync(id, putDTO);
        return Ok(response);
    }

    [HttpDelete("users/{id:guid}")]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        var response = await userService.DeleteAsync(id);
        return Ok(response);
    }
    #endregion
    #region Blog
    [HttpGet("blogs")]
    [Authorize(Policy = Permissions.Blogs)]
    public async Task<IActionResult> GetAllBlogs(CancellationToken cancellationToken = default)
    {
        var response = await blogService.GetAllAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("blogs/{id:guid}")]
    [Authorize(Policy = Permissions.Blogs)]
    public async Task<IActionResult> GetBlogById(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await blogService.GetByIdAsync(id,cancellationToken);
        return Ok(response);
    }
    [HttpPost("blogs")]
    [Authorize(Policy = Permissions.Blogs)]
    [RequestSizeLimit(5 * 1024 * 1024)] // one logo of up to 2MB
    public async Task<IActionResult> CreateBlog([FromForm] BlogPostDTO dto, CancellationToken cancellationToken = default)
    {
        var response = await blogService.CreateAsync(dto,cancellationToken);
        return StatusCode(response.StatusCode, response);
    }
    [HttpPut("blogs/{id:guid}")]
    [Authorize(Policy = Permissions.Blogs)]
    [RequestSizeLimit(5 * 1024 * 1024)] // one logo of up to 2MB
    public async Task<IActionResult> UpdateBlog(Guid id, [FromForm] BlogPutDTO dto, CancellationToken cancellationToken = default)
    {
        var response = await blogService.UpdateAsync(id,dto,cancellationToken);
        return Ok(response);
    }
    [HttpDelete("blogs/{id:guid}")]
    [Authorize(Policy = Permissions.Blogs)]
    public async Task<IActionResult> DeleteBlog(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await blogService.DeleteAsync(id, cancellationToken);
        return Ok(response);
    }

    #endregion

    #region Seo
    [HttpGet("seo")]
    [Authorize(Policy = Permissions.Seo)]
    public async Task<IActionResult> GetSeo(CancellationToken cancellationToken = default)
    {
        var response = await seoService.GetAsync(cancellationToken);
        return Ok(response);
    }

    [HttpPut("seo")]
    [Authorize(Policy = Permissions.Seo)]
    [RequestSizeLimit(10 * 1024 * 1024)] // up to three images of 2MB
    public async Task<IActionResult> UpdateSeo([FromForm] SeoSettingsPutDTO putDTO, CancellationToken cancellationToken = default)
    {
        var response = await seoService.UpdateSettingsAsync(putDTO, cancellationToken);
        return Ok(response);
    }

    [HttpPut("seo/pages/{page}")]
    [Authorize(Policy = Permissions.Seo)]
    public async Task<IActionResult> UpdateSeoPage(PageKey page, PageSeoPutDTO putDTO, CancellationToken cancellationToken = default)
    {
        var response = await seoService.UpdatePageAsync(page, putDTO, cancellationToken);
        return Ok(response);
    }
    #endregion
}
