class StatisticsInlineEditor {
    constructor() {
        this.editingRows = new Set();
        this.originalData = new Map();
        this.hobbies = [];
        this.units = [];
        this.init();
    }
    
    async init() {
        await this.loadSelectOptions();
        this.bindEvents();
    }

    async loadSelectOptions() {
        try {
            const hobbiesResponse = await fetch(`/Statistics/GetHobbies`);
            this.hobbies = await hobbiesResponse.json();
            
            const unitsResponse = await fetch(`/Statistics/GetUnits`);
            this.units = unitsResponse.json();
        } catch(error) {
            console.error('Error loading select options: ', error);
            this.extractOptionsFromViewBag();
        }
    }

    extractOptionsFromViewBag() {
        const hobbySelect = document.getElementById('hobbySelect');
        if (hobbySelect) {
            this.hobbies = Array.from(hobbySelect.options)
                .filter(option => option.value !== '0')
                .map(option => ({
                    id: parseInt(option.value),
                    name: option.text
                }));
        }
        
        const unitSelect = document.getElementById('unitSelect');
        if (unitSelect) {
            this.units = Array.from(unitSelect.options)
                .filter(option => option.value !== '0')
                .map(option => ({
                    id: parseInt(option.value),
                    name: option.text
                }));
        }
    }

    bindEvents() {
        document.addEventListener('click', (e) => {
            const editBtn = e.target.closest('.edit-btn');
            if (editBtn) {
                e.preventDefault();
                const rowId = editBtn.dataset.entryId;
                this.enterEditMode(rowId);
            }
        });
        
        document.addEventListener('click', (e) => {
           const saveBtn = e.target.closest('.save-btn');
           if (saveBtn) {
               e.preventDefault();
               const rowId = saveBtn.dataset.rowId;
               this.saveRow(rowId);
           }
        });
        
        document.addEventListener('click', (e) => {
            const cancelBtn = e.target.closest('.cancel-btn');
            if (cancelBtn) {
                e.preventDefault();
                const rowId = cancelBtn.dataset.rowId;
                this.cancelEdit(rowId);
            }
        });
        
        document.addEventListener('keydown', (e) => {
            if (e.key === 'Enter' && e.target.classList.contains('edit-input')) {
                e.preventDefault();
                const row = e.target.closest('tr');
                const rowId = row.dataset.entryId;
                this.saveRow(rowId);
            }
        });
        
        document.addEventListener('keydown', (e) => {
            if (e.key === 'Escape' && e.target.classList.contains('edit-input')) {
                e.preventDefault();
                const row = e.target.closest('tr');
                const rowId = row.dataset.entryId;
                this.cancelEdit(rowId);
            }
        });
    }

    enterEditMode(rowId) {
        if (this.editingRows.has(rowId)) return;
        
        const row = document.querySelector(`tr[data-entry-id="${rowId}"]`);
        if (!row) return;
        
        this.originalData.set(rowId, this.extractRowData(row));
        this.editingRows.add(rowId);
        this.transformRowToEditMode(row, rowId);
    }

    extractRowData(row) {
        const dateCell = row.querySelector('td[data-field="date"]');
        const hobbyCell = row.querySelector('td[data-field="hobby"]');
        const valueCell = row.querySelector('td[data-field="value"]');
        const moodCell = row.querySelector('td[data-field="mood"]');
        const noteCell = row.querySelector('td[data-field="note"]');

        const dateOriginal = dateCell?.dataset?.original || '';
        const dateText = dateCell ? dateCell.textContent.trim(): '';

        const unitName = valueCell?.dataset?.unit || '';
        const moodHtml = moodCell ? moodCell.innerHTML : '';

        let moodValue = '';
        if (moodCell) {
            const badge = moodCell.querySelector('.badge');
            if (badge) {
                const m = badge.textContent.trim().match(/^(\d+)/);
                moodValue = m ? m[1] : '';
            }
        }

        const hobbyHtml = hobbyCell ? hobbyCell.innerHTML : '';
        const hobbyName = hobbyCell ? hobbyCell.textContent.trim() : '';
        const hobbyId = row.dataset.hobbyId || null;

        let valueNumber = '';
        if (valueCell) {
            const rawText = valueCell.textContent.trim();
            const m = rawText.match(/([0-9]+(?:[\.,][0-9]+)?)/);
            valueNumber = m ? m[1].replace(',', '.') : '';  // Важно m[1]
        }

        const noteText = noteCell ? (noteCell.textContent.trim() === '—' ? '' : noteCell.textContent.trim()) : '';

        return {
            date: dateOriginal || dateText,
            hobbyId,
            hobbyName,
            hobbyHtml,
            value: valueNumber,
            unit: unitName,
            mood: moodValue,
            moodHtml,
            note: noteText,
            actionsHtml: row.lastElementChild?.innerHTML || ''
        };
    }

    transformRowToEditMode(row, rowId) {
        const selectedHobbyIds = window.selectedHobbyIds || [];
        const data = this.originalData.get(rowId);

        const dateCell  = row.querySelector('td[data-field="date"]');
        const hobbyCell = row.querySelector('td[data-field="hobby"]'); // может быть null
        const valueCell = row.querySelector('td[data-field="value"]');
        const moodCell  = row.querySelector('td[data-field="mood"]');
        const noteCell  = row.querySelector('td[data-field="note"]');
        const actionsCell = row.lastElementChild;

        // date
        if (dateCell)
            dateCell.innerHTML = `<input type="date" class="form-control form-control-sm edit-input" value="${data.date}">`;

        // hobby select
        if (hobbyCell)
            hobbyCell.innerHTML = this.createHobbySelect(data.hobbyId);

        // value
        if (valueCell)
            valueCell.innerHTML = `
            <div class="input-group input-group-sm">
                <input type="number" step="0.01" class="form-control edit-input" value="${data.value}">
                <span class="input-group-text">${data.unit}</span>
            </div>`;

        // mood
        if (moodCell)
            moodCell.innerHTML = `
            <select class="form-select form-select-sm edit-input">
                <option value="">—</option>
                ${Array.from({length: 10}, (_, i) => {
                const val = i + 1;
                return `<option value="${val}" ${val == data.mood ? 'selected' : ''}>${val}</option>`;
            }).join('')}
            </select>`;

        // note
        if (noteCell)
            noteCell.innerHTML = `<input type="text" class="form-control form-control-sm edit-input" value="${data.note}" maxlength="250">`;

        // actions
        if (actionsCell)
            actionsCell.innerHTML = `
            <div class="btn-group btn-group-sm">
                <button type="button" class="btn btn-success save-btn" data-row-id="${rowId}">
                    <i class="fas fa-check"></i> Save
                </button>
                <button type="button" class="btn btn-secondary cancel-btn" data-row-id="${rowId}">
                    <i class="fas fa-times"></i> Cancel
                </button>
            </div>`;
    }


    createHobbySelect(currentHobbyId) {
        const options = this.hobbies.map(hobby =>
            `<option value="${hobby.id}" ${hobby.id == currentHobbyId ? 'selected' : ''}>${hobby.name}</option>`
        ).join('');
        
        return `<select class="form-select form-select-sm edit-input">${options}</select>`;
    }
    
    async saveRow(rowId) {
        const row = document.querySelector(`tr[data-entry-id="${rowId}"]`);
        if (!row) return;
        
        const formData = this.collectFormData(row, rowId);
        
        try {
            const token = document.querySelector('input[name = "__RequestVerificationToken"]')?.value;
            
            const response = await fetch(`/Statistics/EditAjax/${rowId}`,{
                method: 'POST',
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded',
                    'RequestVerificationToken': token
                },
                body: new URLSearchParams({
                    ...formData,
                    '__RequestVerificationToken': token
                })
            });
            
            if (!response.ok) {
                const errorText = await response.text();
                console.error('Server error: ', response.status, errorText);
                throw new Error(`Server error: ${response.status}`);
            }
            
            const result = await response.json();
            
            if (result.success) {
                this.exitEditMode(rowId, true);
                this.showSuccessMessage('Entry updated successfully');
            } else {
                throw new Error(result.message || 'Server Error');
            }
        } catch (error) {
            console.error('Error saving row: ', error);
            this.showErrorMessage(`Error saving changes: ${error.message}`);
        }
    }
    
    collectFormData(row, rowId) {
        const inputs = row.querySelectorAll('.edit-input');
        const selectedHobbyIds = window.selectedHobbyIds || [];
        const originalData = this.originalData.get(rowId);
        
        const data = {
            Id: rowId,
            Date: '',
            HobbyId: originalData.hobbyId,
            Value: '',
            MoodRating: '',
            Note: ''
        };
        
        let inputIndex = 0;
        
        // changing area
        
        // date
        data.Date = inputs[inputIndex].value;
        inputIndex++;
        
        // hobby
        if (selectedHobbyIds.length !== 1) {
            data.HobbyId = inputs[inputIndex].value;
            inputIndex++;
        }
        
        // value
        data.Value = inputs[inputIndex].value;
        inputIndex++;
        
        // mood
        data.MoodRating = inputs[inputIndex].value;
        inputIndex++;
        
        // note
        data.Note = inputs[inputIndex].value;
        
        return data;
    }
    
    cancelEdit(rowId) {
        this.exitEditMode(rowId, false);
    }
    
    exitEditMode(rowId, saved = false) {
        const row = document.querySelector(`tr[data-entry-id="${rowId}"]`);
        if (!row) return;
        
        if (!saved) {
            const originalData = this.originalData.get(rowId);
            if (originalData) {
                this.restoreRowFormData(row, originalData);
            }
        } else {
            this.updateRowDisplay(row, rowId);
        }
        
        this.editingRows.delete(rowId);
        this.originalData.delete(rowId);
    }
    
    restoreRowFormData(row, data) {
        const dateCell  = row.querySelector('td[data-field="date"]');
        const hobbyCell = row.querySelector('td[data-field="hobby"]'); // может быть null
        const valueCell = row.querySelector('td[data-field="value"]');
        const moodCell  = row.querySelector('td[data-field="mood"]');
        const noteCell  = row.querySelector('td[data-field="note"]');
        const actionsCell = row.lastElementChild;
        
        if (dateCell)
            dateCell.innerHTML = this.formatDateForDisplay(data.date);
        
        if (hobbyCell)
            hobbyCell.innerHTML = data.hobbyHtml;
        
        if (valueCell)
            valueCell.innerHTML = `${data.value} <span class="text-muted">${data.unit}</span>`;
        
        if (moodCell)
            moodCell.innerHTML = data.moodHtml;
        
        if (noteCell)
            noteCell.innerHTML = data.note || '—';
        
        if (actionsCell)
            actionsCell.innerHTML = data.actionsHtml;
    }

    updateRowDisplay(row, rowId) {
        const data = this.originalData.get(rowId);
        if (!data) return;

        const dateCell  = row.querySelector('td[data-field="date"]');
        const hobbyCell = row.querySelector('td[data-field="hobby"]');
        const valueCell = row.querySelector('td[data-field="value"]');
        const moodCell  = row.querySelector('td[data-field="mood"]');
        const noteCell  = row.querySelector('td[data-field="note"]');
        const actionsCell = row.lastElementChild;

        if (dateCell)  dateCell.innerHTML  = this.formatDateForDisplay(data.date);
        if (hobbyCell) hobbyCell.innerHTML = data.hobbyHtml;
        if (valueCell) valueCell.innerHTML = `${data.value} <span class="text-muted">${data.unit}</span>`;
        if (moodCell)  moodCell.innerHTML  = data.moodHtml;
        if (noteCell)  noteCell.innerHTML  = data.note || '—';

        if (actionsCell)
            actionsCell.innerHTML = `
            <div class="btn-group btn-group-sm">
                <button type="button" class="btn btn-outline-warning edit-btn" data-entry-id="${rowId}">
                    <i class="fas fa-edit"></i> Edit
                </button>
                <button type="button" class="btn btn-outline-danger delete-btn" onclick="deleteEntry(${rowId})">
                    <i class="fas fa-trash"></i> Delete
                </button>
            </div>`;
    }


    formatDateForDisplay(dateStr) {
        const date = new Date(dateStr);
        return date.toLocaleDateString('ru-RU');
    }
    
    showSuccessMessage(message) {
        this.showToast(message, 'success');
    }
    
    showErrorMessage(message) {
        this.showToast(message, 'error');
    }

    showToast(message, type = 'success') {
        const container = document.getElementById('toast-container');
        if (!container) {
            console.warn('Toast container not found, falling back to alert');
            alert(message);
            return;
        }

        const toast = document.createElement('div');
        const toastId = 'toast-' + Date.now();
        toast.id = toastId;

        if (type === 'success') {
            toast.className = 'success-toast';
            toast.innerHTML = `
            <div class="success-icon">
                <i class="fas fa-check text-white"></i>
            </div>
            <span>${message}</span>
        `;
        } else if (type === 'error') {
            toast.className = 'error-toast';
            toast.innerHTML = `
            <div class="error-icon">
                <i class="fas fa-times text-white"></i>
            </div>
            <span>${message}</span>
        `;
        }
        
        container.appendChild(toast);
        
        setTimeout(() => {
            const toastElement = document.getElementById(toastId);
            if (toastElement) {
                toastElement.classList.add('fade-out');
                
                setTimeout(() => {
                    if (toastElement && toastElement.parentNode) {
                        toastElement.parentNode.removeChild(toastElement);
                    }
                }, 300);
            }
        }, 3000);
        
        return toastId;
    }
    
    closeToast(toastId) {
        const toastElement = document.getElementById(toastId);
        if (toastElement) {
            toastElement.classList.add('fade-out');
            setTimeout(() => {
                if (toastElement && toastElement.parentNode) {
                    toastElement.parentNode.removeChild(toastElement);
                }
            }, 300);
        }
    }
}

document.addEventListener('DOMContentLoaded', function() {
    window.statisticsInlineEditor = new StatisticsInlineEditor();
});