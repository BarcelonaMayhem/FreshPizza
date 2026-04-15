// ========== ФУНКЦИИ КОНСТРУКТОРА СЕТОВ ==========
let setBuilderData = null;
let setSelections = { pizzas: [], burgers: [], drinks: [], snacks: [] };
let currentSetType = null;
let currentStep = 0;
let currentDiscount = 0;
let steps = [];

function renderSetStep() {
    const step = steps[currentStep];
    if (!step) {
        finishSetBuilder();
        return;
    }

    let categoryItems = [];
    if (setBuilderData) {
        if (step.category === 'pizzas') categoryItems = setBuilderData.filter(p => p.category === 'Pizza');
        else if (step.category === 'burgers') categoryItems = setBuilderData.filter(p => p.category === 'Burger');
        else if (step.category === 'drinks') categoryItems = setBuilderData.filter(p => p.category === 'Drink');
        else if (step.category === 'snacks') categoryItems = setBuilderData.filter(p => p.category === 'Snack');
    }

    const selectedCount = (setSelections[step.category] || []).length;

    let html = `
        <h3 style="margin-bottom: 20px;">${step.title}</h3>
        <div style="margin-bottom: 15px; color: #7f8c8d;">Выбрано: ${selectedCount} ${step.max ? 'из ' + step.max : ''}</div>
        <div style="display: grid; grid-template-columns: repeat(auto-fill, minmax(200px, 1fr)); gap: 15px; max-height: 400px; overflow-y: auto; margin-bottom: 20px;">
    `;

    for (let item of categoryItems) {
        const isSelected = (setSelections[step.category] || []).some(i => i.id === item.id);
        html += `
            <div class="set-item-card" style="border: 2px solid ${isSelected ? '#4caf50' : '#e0e0e0'}; border-radius: 10px; padding: 12px; cursor: pointer; background: ${isSelected ? '#e8f5e9' : 'white'};" onclick="toggleSetItem('${step.category}', ${item.id}, '${escapeHtml(item.name)}', ${item.price})">
                <div style="font-weight: bold;">${escapeHtml(item.name)}</div>
                <div style="color: #1e88e5;">${item.price} ₽</div>
            </div>
        `;
    }

    html += `</div><div style="display: flex; justify-content: space-between; margin-top: 20px;">`;
    if (currentStep > 0) {
        html += `<button onclick="prevSetStep()" style="background: #1e88e5; color: white; border: none; padding: 10px 25px; border-radius: 25px; cursor: pointer;">← Назад</button>`;
    } else {
        html += `<div></div>`;
    }

    const canProceed = step.max === null ? selectedCount > 0 : selectedCount >= step.max;
    html += `<button onclick="nextSetStep()" style="background: ${canProceed ? '#4caf50' : '#b0bec5'}; color: white; border: none; padding: 10px 25px; border-radius: 25px; cursor: ${canProceed ? 'pointer' : 'not-allowed'};" ${!canProceed ? 'disabled' : ''}>${currentStep === steps.length - 1 ? 'Готово' : 'Далее →'}</button>`;
    html += `</div>`;

    document.getElementById('set-builder-body').innerHTML = html;
}

function toggleSetItem(category, id, name, price) {
    const step = steps[currentStep];
    if (!setSelections[category]) setSelections[category] = [];
    const currentList = setSelections[category];
    const existingIndex = currentList.findIndex(i => i.id === id);

    if (existingIndex !== -1) {
        currentList.splice(existingIndex, 1);
    } else {
        if (step.max !== null && currentList.length >= step.max) {
            alert(`Можно выбрать не более ${step.max} позиций`);
            return;
        }
        currentList.push({ id, name, price, quantity: 1 });
    }
    renderSetStep();
}

function prevSetStep() {
    if (currentStep > 0) {
        currentStep--;
        renderSetStep();
    }
}

function nextSetStep() {
    const step = steps[currentStep];
    const selectedCount = (setSelections[step.category] || []).length;
    const canProceed = step.max === null ? selectedCount > 0 : selectedCount >= step.max;

    if (!canProceed) {
        alert(`Пожалуйста, выберите ${step.max ? 'необходимое количество' : 'хотя бы одну'} позицию`);
        return;
    }

    if (currentStep < steps.length - 1) {
        currentStep++;
        renderSetStep();
    } else {
        finishSetBuilder();
    }
}

function finishSetBuilder() {
    let originalTotal = 0;
    let itemsText = [];

    for (let cat of ['pizzas', 'burgers', 'drinks', 'snacks']) {
        const items = setSelections[cat] || [];
        for (let item of items) {
            originalTotal += item.price * (item.quantity || 1);
            itemsText.push(`${item.name} x${item.quantity || 1}`);
        }
    }

    const discountAmount = originalTotal * currentDiscount / 100;
    const finalTotal = originalTotal - discountAmount;

    let setName = '';
    if (currentSetType === 'double') setName = 'Двойной сет';
    else if (currentSetType === 'company') setName = 'Сет на компанию';
    else setName = 'ФрешСтоп';

    const setProduct = {
        id: Date.now(),
        name: `${setName} (${itemsText.join(', ')})`,
        price: Math.round(finalTotal),
        quantity: 1
    };

    if (window.addToCart) {
        window.addToCart(setProduct, 1);
        alert('Сет добавлен в корзину!');
        closeSetModal();
    }
}

function closeSetModal() {
    const modal = document.getElementById('setBuilderModal');
    if (modal) modal.style.display = 'none';
    setBuilderData = null;
    setSelections = { pizzas: [], burgers: [], drinks: [], snacks: [] };
}

function openSetModal(setType, discount) {
    console.log('Opening set modal:', setType, discount);

    // Создаем модальное окно если его нет
    let modal = document.getElementById('setBuilderModal');
    if (!modal) {
        modal = document.createElement('div');
        modal.id = 'setBuilderModal';
        modal.className = 'modal';
        modal.innerHTML = `
            <div class="modal-content" style="max-width: 800px; max-height: 90vh;">
                <div class="modal-header">
                    <h2>Конструктор сета</h2>
                    <button class="close-modal" onclick="closeSetModal()">&times;</button>
                </div>
                <div class="modal-body" id="set-builder-body">
                    <div style="text-align: center; padding: 40px;">Загрузка...</div>
                </div>
            </div>
        `;
        document.body.appendChild(modal);
    }

    currentSetType = setType;
    currentDiscount = discount;
    currentStep = 0;
    setSelections = { pizzas: [], burgers: [], drinks: [], snacks: [] };

    // Определяем шаги
    steps = [];
    if (setType === 'double') {
        steps.push({ category: 'pizzas', title: 'Выберите 2 пиццы', max: 2 });
        steps.push({ category: 'drinks', title: 'Выберите 2 напитка', max: 2 });
        steps.push({ category: 'snacks', title: 'Выберите 2 закуски', max: 2 });
    } else if (setType === 'company') {
        steps.push({ category: 'pizzas', title: 'Выберите 4 пиццы', max: 4 });
        steps.push({ category: 'drinks', title: 'Выберите напитки (сколько хотите)', max: null });
        steps.push({ category: 'snacks', title: 'Выберите закуски (сколько хотите)', max: null });
    } else if (setType === 'freshstop') {
        steps.push({ category: 'burgers', title: 'Выберите 2 бургера', max: 2 });
        steps.push({ category: 'drinks', title: 'Выберите 2 напитка', max: 2 });
        steps.push({ category: 'snacks', title: 'Выберите 2 закуски', max: 2 });
    }

    // Загружаем товары
    fetch('/api/products')
        .then(res => res.json())
        .then(data => {
            setBuilderData = data;
            renderSetStep();
            document.getElementById('setBuilderModal').style.display = 'flex';
        })
        .catch(err => {
            console.error('Error loading products:', err);
            document.getElementById('set-builder-body').innerHTML = '<div style="text-align: center; padding: 40px; color: red;">Ошибка загрузки товаров</div>';
        });
}

function escapeHtml(text) {
    if (!text) return '';
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

// Делаем функции глобальными
window.openSetModal = openSetModal;
window.closeSetModal = closeSetModal;
window.toggleSetItem = toggleSetItem;
window.prevSetStep = prevSetStep;
window.nextSetStep = nextSetStep;
window.openModal = function (product) {
    currentProduct = product;
    modalQuantity = 1;
    document.getElementById('modal-name').innerText = product.name;
    document.getElementById('modal-desc').innerText = product.desc || '';
    document.getElementById('modal-price').innerText = product.price + ' ₽';
    document.getElementById('modal-quantity').innerText = modalQuantity;

    // Отображаем картинку
    const modalImage = document.getElementById('modal-image');
    const modalPlaceholder = document.getElementById('modal-image-placeholder');

    console.log('Product imageUrl:', product.imageUrl);

    if (product.imageUrl && product.imageUrl !== '' && product.imageUrl !== 'null') {
        modalImage.src = product.imageUrl;
        modalImage.style.display = 'block';
        modalPlaceholder.style.display = 'none';
    } else {
        modalImage.style.display = 'none';
        modalPlaceholder.style.display = 'flex';
    }

    document.getElementById('productModal').style.display = 'flex';
};