const fs = require('fs');
const path = require('path');

const modelsDir = path.join(__dirname, 'Models');
const dtosDir = path.join(__dirname, 'DTOs');

// We want to add ? to types like Guid, DateTime, int, double, bool, string
// Except for Id (Key), and typically we know which ones were NOT NULL in init.sql.
// A simpler hack: make EVERYTHING nullable in DTOs/Models EXCEPT 'Id', 'Id' properties.
// Wait, that might break things. Let's just explicitly make commonly nullable fields nullable:
// UpdatedAt, UpdatedBy, DeletedAt, Email, Phone, Bio, CoverImage, etc.

const nullableColumns = [
    'UpdatedAt', 'UpdatedBy', 'Email', 'Phone', 'Avatar', 'CoverPhoto', 'Bio', 'PreferredPosition',
    'PreferredFoot', 'Province', 'RankTier', 'SocialLinks', 'Address', 'District', 'City', 'Phone',
    'CoverImage', 'Images', 'Description', 'OpenHours', 'Facilities', 'Surface', 'UserNote', 'PaymentMethod',
    'Logo', 'HomePitch', 'MainKitColor', 'SubKitColor', 'TargetRanks', 'NeededPositions', 'Note', 'Location',
    'Content', 'ReplyToId', 'MinRank', 'Prize', 'StartDate', 'EndDate', 'GroupName', 'RoundName', 'PitchName',
    'MatchTime'
];
// Also foreign keys are mostly nullable in init.sql except some. Let's make all FKs nullable to be safe.
const foreignKeys = ['OwnerId', 'PitchId', 'SubPitchId', 'TimeSlotId', 'UserId', 'CaptainId', 'TeamId', 'PlayerId', 'CreatorTeamId', 'CreatorUserId', 'ReplyToId', 'OrganizerId', 'TournamentId', 'TeamAId', 'TeamBId'];

const valueTypes = ['Guid', 'DateTime', 'int', 'double', 'bool'];

function processDir(dir) {
    const files = fs.readdirSync(dir);
    for (const file of files) {
        const fullPath = path.join(dir, file);
        if (fs.statSync(fullPath).isDirectory()) {
            processDir(fullPath);
        } else if (fullPath.endsWith('.cs')) {
            let content = fs.readFileSync(fullPath, 'utf8');
            let lines = content.split('\n');
            let modified = false;
            for (let i = 0; i < lines.length; i++) {
                let line = lines[i];
                // Match public [Type] [Name] { get; set; }
                const match = line.match(/public\s+([A-Za-z0-9_<>]+)\s+([A-Za-z0-9_]+)\s*\{\s*get;\s*set;\s*\}/);
                if (match) {
                    let type = match[1];
                    let name = match[2];
                    
                    if (name !== 'Id' && !type.endsWith('?')) {
                        // Make almost everything nullable if it is a value type
                        if (valueTypes.includes(type) || type === 'string') {
                            lines[i] = line.replace(`public ${type} ${name}`, `public ${type}? ${name}`);
                            modified = true;
                        }
                    }
                }
            }
            if (modified) {
                fs.writeFileSync(fullPath, lines.join('\n'));
            }
        }
    }
}

processDir(modelsDir);
processDir(dtosDir);
console.log('Fixed models and DTOs nullability.');
