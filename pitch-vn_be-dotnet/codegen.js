const fs = require('fs');
const path = require('path');

const initSqlPath = path.join(__dirname, '..', '..', 'db', 'init.sql');
const sql = fs.readFileSync(initSqlPath, 'utf8');

const tables = [];
const tableRegex = /CREATE TABLE (\w+) \(([\s\S]*?)\);/g;
let match;
while ((match = tableRegex.exec(sql)) !== null) {
    const tableName = match[1];
    const columnsText = match[2];
    
    // Simple column parsing
    const columns = [];
    const lines = columnsText.split('\n').map(l => l.trim()).filter(l => l && !l.startsWith('--') && !l.startsWith('PRIMARY KEY'));
    for (const line of lines) {
        const parts = line.split(' ');
        if (parts.length >= 2) {
            let name = parts[0];
            let type = parts[1].replace(',', '');
            if (name === 'PRIMARY' || name === 'FOREIGN' || name === 'UNIQUE') continue;
            
            // map sql type to C# type
            let csType = 'string';
            if (type.includes('UUID')) csType = 'Guid';
            else if (type.includes('VARCHAR') || type.includes('TEXT')) csType = 'string';
            else if (type.includes('INT') || type.includes('SERIAL')) csType = 'int';
            else if (type.includes('DECIMAL') || type.includes('FLOAT')) csType = 'double';
            else if (type.includes('BOOLEAN')) csType = 'bool';
            else if (type.includes('TIMESTAMP') || type.includes('DATE') || type.includes('TIME')) csType = 'DateTime';
            else if (type.includes('JSONB')) csType = 'string';
            
            // if it's an enum, we just map it to string for now to keep it simple, or generate Enums. Let's use string.
            
            columns.push({ name, type: csType });
        }
    }
    
    tables.push({ name: tableName, columns });
}

function toPascalCase(str) {
    return str.split('_').map(w => w.charAt(0).toUpperCase() + w.slice(1)).join('');
}

function toCamelCase(str) {
    const pascal = toPascalCase(str);
    return pascal.charAt(0).toLowerCase() + pascal.slice(1);
}

function getEntityName(tableName) {
    let name = toPascalCase(tableName);
    if (name.endsWith('ies')) return name.slice(0, -3) + 'y';
    if (name.endsWith('s') && !name.endsWith('ss')) return name.slice(0, -1);
    return name;
}

const outDir = __dirname;
const namespace = 'pitch_vn_be_dotnet';

tables.forEach(table => {
    const entityName = getEntityName(table.name);
    
    // 1. Model
    let modelCode = `using System;\nusing System.ComponentModel.DataAnnotations;\nusing System.ComponentModel.DataAnnotations.Schema;\n\nnamespace ${namespace}.Models\n{\n    [Table("${table.name}")]\n    public class ${entityName}\n    {\n`;
    table.columns.forEach(col => {
        let colName = toPascalCase(col.name);
        modelCode += `        [Column("${col.name}")]\n`;
        if (col.name === 'id') modelCode += `        [Key]\n`;
        modelCode += `        public ${col.type} ${colName} { get; set; }\n\n`;
    });
    modelCode += `    }\n}\n`;
    fs.mkdirSync(path.join(outDir, 'Models'), { recursive: true });
    fs.writeFileSync(path.join(outDir, 'Models', `${entityName}.cs`), modelCode);
    
    // 2. DTOs
    let dtoDir = path.join(outDir, 'DTOs', entityName);
    fs.mkdirSync(dtoDir, { recursive: true });
    
    // CreateDTO
    let createDtoCode = `using System;\n\nnamespace ${namespace}.DTOs.${entityName}\n{\n    public class Create${entityName}Dto\n    {\n`;
    table.columns.forEach(col => {
        if (['id', 'created_at', 'updated_at', 'is_deleted', 'updated_by'].includes(col.name)) return;
        createDtoCode += `        public ${col.type} ${toPascalCase(col.name)} { get; set; }\n`;
    });
    createDtoCode += `    }\n}\n`;
    fs.writeFileSync(path.join(dtoDir, `Create${entityName}Dto.cs`), createDtoCode);

    // UpdateDTO
    let updateDtoCode = `using System;\n\nnamespace ${namespace}.DTOs.${entityName}\n{\n    public class Update${entityName}Dto\n    {\n`;
    table.columns.forEach(col => {
        if (['id', 'created_at', 'updated_at', 'is_deleted', 'updated_by'].includes(col.name)) return;
        updateDtoCode += `        public ${col.type} ${toPascalCase(col.name)} { get; set; }\n`;
    });
    updateDtoCode += `    }\n}\n`;
    fs.writeFileSync(path.join(dtoDir, `Update${entityName}Dto.cs`), updateDtoCode);

    // 3. Service Interface
    let iServiceCode = `using System;\nusing System.Collections.Generic;\nusing System.Threading.Tasks;\nusing ${namespace}.Models;\nusing ${namespace}.DTOs.${entityName};\n\nnamespace ${namespace}.Services.${entityName}Service\n{\n    public interface I${entityName}Service\n    {\n        Task<IEnumerable<${entityName}>> GetAllAsync();\n        Task<${entityName}> GetByIdAsync(Guid id);\n        Task<${entityName}> CreateAsync(Create${entityName}Dto dto);\n        Task<${entityName}> UpdateAsync(Guid id, Update${entityName}Dto dto);\n        Task<bool> DeleteAsync(Guid id);\n    }\n}\n`;
    fs.mkdirSync(path.join(outDir, 'Services', `${entityName}Service`), { recursive: true });
    fs.writeFileSync(path.join(outDir, 'Services', `${entityName}Service`, `I${entityName}Service.cs`), iServiceCode);

    // 4. Service Implementation
    let serviceCode = `using System;\nusing System.Collections.Generic;\nusing System.Threading.Tasks;\nusing Microsoft.EntityFrameworkCore;\nusing ${namespace}.Data;\nusing ${namespace}.Models;\nusing ${namespace}.DTOs.${entityName};\n\nnamespace ${namespace}.Services.${entityName}Service\n{\n    public class ${entityName}Service : I${entityName}Service\n    {\n        private readonly AppDbContext _context;\n\n        public ${entityName}Service(AppDbContext context)\n        {\n            _context = context;\n        }\n\n        public async Task<IEnumerable<${entityName}>> GetAllAsync()\n        {\n            return await _context.${toPascalCase(table.name)}.ToListAsync();\n        }\n\n        public async Task<${entityName}> GetByIdAsync(Guid id)\n        {\n            return await _context.${toPascalCase(table.name)}.FindAsync(id);\n        }\n\n        public async Task<${entityName}> CreateAsync(Create${entityName}Dto dto)\n        {\n            var entity = new ${entityName}\n            {\n`;
    table.columns.forEach(col => {
        if (['id', 'created_at', 'updated_at', 'is_deleted', 'updated_by'].includes(col.name)) return;
        serviceCode += `                ${toPascalCase(col.name)} = dto.${toPascalCase(col.name)},\n`;
    });
    serviceCode += `            };\n            _context.${toPascalCase(table.name)}.Add(entity);\n            await _context.SaveChangesAsync();\n            return entity;\n        }\n\n        public async Task<${entityName}> UpdateAsync(Guid id, Update${entityName}Dto dto)\n        {\n            var entity = await _context.${toPascalCase(table.name)}.FindAsync(id);\n            if (entity == null) return null;\n\n`;
    table.columns.forEach(col => {
        if (['id', 'created_at', 'updated_at', 'is_deleted', 'updated_by'].includes(col.name)) return;
        serviceCode += `            entity.${toPascalCase(col.name)} = dto.${toPascalCase(col.name)};\n`;
    });
    serviceCode += `\n            _context.${toPascalCase(table.name)}.Update(entity);\n            await _context.SaveChangesAsync();\n            return entity;\n        }\n\n        public async Task<bool> DeleteAsync(Guid id)\n        {\n            var entity = await _context.${toPascalCase(table.name)}.FindAsync(id);\n            if (entity == null) return false;\n            _context.${toPascalCase(table.name)}.Remove(entity);\n            await _context.SaveChangesAsync();\n            return true;\n        }\n    }\n}\n`;
    fs.writeFileSync(path.join(outDir, 'Services', `${entityName}Service`, `${entityName}Service.cs`), serviceCode);

    // 5. Controller
    let controllerCode = `using System;\nusing System.Threading.Tasks;\nusing Microsoft.AspNetCore.Mvc;\nusing ${namespace}.Services.${entityName}Service;\nusing ${namespace}.DTOs.${entityName};\n\nnamespace ${namespace}.Controllers\n{\n    [ApiController]\n    [Route("api/v1/[controller]")]\n    public class ${toPascalCase(table.name)}Controller : ControllerBase\n    {\n        private readonly I${entityName}Service _service;\n\n        public ${toPascalCase(table.name)}Controller(I${entityName}Service service)\n        {\n            _service = service;\n        }\n\n        [HttpGet]\n        public async Task<IActionResult> GetAll()\n        {\n            return Ok(await _service.GetAllAsync());\n        }\n\n        [HttpGet("{id}")]\n        public async Task<IActionResult> GetById(Guid id)\n        {\n            var entity = await _service.GetByIdAsync(id);\n            if (entity == null) return NotFound();\n            return Ok(entity);\n        }\n\n        [HttpPost]\n        public async Task<IActionResult> Create([FromBody] Create${entityName}Dto dto)\n        {\n            var entity = await _service.CreateAsync(dto);\n            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);\n        }\n\n        [HttpPut("{id}")]\n        public async Task<IActionResult> Update(Guid id, [FromBody] Update${entityName}Dto dto)\n        {\n            var entity = await _service.UpdateAsync(id, dto);\n            if (entity == null) return NotFound();\n            return Ok(entity);\n        }\n\n        [HttpDelete("{id}")]\n        public async Task<IActionResult> Delete(Guid id)\n        {\n            var result = await _service.DeleteAsync(id);\n            if (!result) return NotFound();\n            return NoContent();\n        }\n    }\n}\n`;
    fs.mkdirSync(path.join(outDir, 'Controllers'), { recursive: true });
    fs.writeFileSync(path.join(outDir, 'Controllers', `${toPascalCase(table.name)}Controller.cs`), controllerCode);
});

// Update AppDbContext.cs
let dbContextCode = `using Microsoft.EntityFrameworkCore;\nusing ${namespace}.Models;\n\nnamespace ${namespace}.Data\n{\n    public class AppDbContext : DbContext\n    {\n        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)\n        {\n        }\n\n`;
tables.forEach(table => {
    dbContextCode += `        public DbSet<${getEntityName(table.name)}> ${toPascalCase(table.name)} { get; set; }\n`;
});
dbContextCode += `\n        protected override void OnModelCreating(ModelBuilder modelBuilder)\n        {\n            base.OnModelCreating(modelBuilder);\n        }\n    }\n}\n`;
fs.writeFileSync(path.join(outDir, 'Data', 'AppDbContext.cs'), dbContextCode);

// Generate Program.cs snippet
let programSnippet = `\n// Add to Program.cs before builder.Build()\n`;
tables.forEach(table => {
    programSnippet += `builder.Services.AddScoped<I${getEntityName(table.name)}Service, ${getEntityName(table.name)}Service>();\n`;
});
fs.writeFileSync(path.join(outDir, 'Program_Snippet.txt'), programSnippet);

console.log('Code generation completed.');
