<template>
    <header class="app-header">
        <span class="app-header__logo">
            <v-icon icon="mdi-credit-card-outline" size="2.4rem" />
        </span>
        <h1 class="app-header__title">ATM</h1>
    </header>
</template>

<style scoped lang="scss">
.app-header {
    display: flex;
    align-items: center;
    gap: 1.2rem;

    &__logo {
        display: flex;
        align-items: center;
        justify-content: center;
        width: 4.4rem;
        height: 4.4rem;
        color: white;
        background: var(--atm-color-primary);
        border-radius: 1.2rem;
    }

    &__title {
        margin: 0;
        font-size: 2rem;
    }
}
</style>
