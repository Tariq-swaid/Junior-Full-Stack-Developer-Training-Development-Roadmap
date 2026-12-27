import {
  createContext,
  useContext,
  useMemo,
  useState,
  useCallback,
} from "react";
import i18n, { applyDocumentDirection } from "../i18n";

const LanguageContext = createContext(null);

export function LanguageProvider({ children }) {
  const [lang, setLangState] = useState(() =>
    i18n.language === "en" ? "en" : "ar",
  );

  const setLanguage = useCallback(async (nextLang) => {
    const normalized = nextLang === "en" ? "en" : "ar";
    await i18n.changeLanguage(normalized);
    applyDocumentDirection(normalized);
    setLangState(normalized);
  }, []);

  const toggleLanguage = useCallback(() => {
    return setLanguage(lang === "ar" ? "en" : "ar");
  }, [lang, setLanguage]);

  const value = useMemo(
    () => ({
      lang,
      dir: lang === "ar" ? "rtl" : "ltr",
      isRtl: lang === "ar",
      setLanguage,
      toggleLanguage,
    }),
    [lang, setLanguage, toggleLanguage],
  );

  return (
    <LanguageContext.Provider value={value}>
      {children}
    </LanguageContext.Provider>
  );
}

export function useLanguage() {
  const ctx = useContext(LanguageContext);
  if (!ctx) throw new Error("useLanguage must be used within LanguageProvider");
  return ctx;
}
